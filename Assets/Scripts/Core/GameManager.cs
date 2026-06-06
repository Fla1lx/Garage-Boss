using System;
using GarageBoss.Config;
using GarageBoss.Economy;
using GarageBoss.Save;
using GarageBoss.UI;
using GarageBoss.Workshop;
using UnityEngine;

namespace GarageBoss.Core
{
    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] private WorkshopBalanceConfig balanceConfig;

        private readonly OfflineIncomeCalculator offlineIncomeCalculator = new OfflineIncomeCalculator();
        private bool initialized;

        public static GameManager Instance { get; private set; }

        public event Action<string> MessageChanged;

        public WorkshopBalanceConfig BalanceConfig => balanceConfig;
        public EconomyManager Economy { get; private set; }
        public UpgradeManager Upgrades { get; private set; }
        public CarQueueManager Queue { get; private set; }
        public WorkshopManager Workshop { get; private set; }
        public SaveManager Save { get; private set; }
        public UIManager UI { get; private set; }
        public string LastMessage { get; private set; } = "Welcome to Garage Boss.";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Screen.orientation = ScreenOrientation.Portrait;
            Application.targetFrameRate = 60;
            InitializeSystems();
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                SaveGame();
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                SaveGame();
            }
        }

        private void OnApplicationQuit()
        {
            SaveGame();
        }

        public bool SendCarToBay()
        {
            if (!initialized || Workshop == null)
            {
                return false;
            }

            bool sent = Workshop.TrySendNextCarToFreeBay();
            SetMessage(sent ? "Car sent to service bay." : "No waiting car or free service bay.");
            return sent;
        }

        public bool PurchaseUpgrade(UpgradeType upgradeType)
        {
            if (!initialized || Upgrades == null)
            {
                return false;
            }

            bool purchased = Upgrades.TryPurchase(upgradeType);
            if (!purchased)
            {
                SetMessage($"Not enough money for {upgradeType}.");
                return false;
            }

            if (upgradeType == UpgradeType.QueueCapacity)
            {
                Queue.SetMaxCapacity(Upgrades.QueueCapacity);
            }
            else if (upgradeType == UpgradeType.ServiceBaySlots)
            {
                Workshop.SetUnlockedServiceBayCount(Upgrades.ServiceBayCount);
            }

            SetMessage($"Purchased {upgradeType} upgrade.");
            SaveGame();
            return true;
        }

        public void SaveGame()
        {
            if (!initialized || Save == null || Economy == null || Upgrades == null)
            {
                return;
            }

            Save.Save(CaptureSaveData());
        }

        private void InitializeSystems()
        {
            if (balanceConfig == null)
            {
                balanceConfig = ScriptableObject.CreateInstance<WorkshopBalanceConfig>();
                balanceConfig.name = "Runtime Workshop Balance Config";
                balanceConfig.hideFlags = HideFlags.HideAndDontSave;
            }

            Save = GetOrAddComponent<SaveManager>();
            Economy = GetOrAddComponent<EconomyManager>();
            Upgrades = GetOrAddComponent<UpgradeManager>();
            Queue = GetOrAddComponent<CarQueueManager>();
            Workshop = GetOrAddComponent<WorkshopManager>();
            UI = UnityEngine.Object.FindFirstObjectByType<UIManager>();
            if (UI == null)
            {
                UI = gameObject.AddComponent<UIManager>();
            }

            bool hadSave = Save.HasSave;
            SaveData saveData = Save.Load(balanceConfig.StartingMoney, balanceConfig.InitialQueueCapacity);

            Economy.Initialize(saveData.Money);
            Upgrades.Initialize(balanceConfig, Economy, saveData);
            Queue.Initialize(balanceConfig, Upgrades.QueueCapacity);
            Workshop.Initialize(balanceConfig, Queue, Economy, Upgrades);
            Workshop.OrderCompleted += HandleOrderCompleted;

            OfflineIncomeResult offlineIncome = hadSave
                ? offlineIncomeCalculator.Calculate(balanceConfig, saveData, Workshop.ServiceBayCount)
                : OfflineIncomeResult.Empty;

            if (offlineIncome.HasIncome)
            {
                Economy.AddMoney(offlineIncome.Amount);
                SetMessage($"Offline income: +{offlineIncome.Amount} for {offlineIncome.CappedSeconds / 60f:0} min.");
                Debug.Log($"Garage Boss offline income: +{offlineIncome.Amount} after {offlineIncome.ElapsedSeconds:0}s away.");
            }
            else
            {
                SetMessage("Garage is open. Send the first car to the bay.");
            }

            UI.Initialize(this, Economy, Queue, Workshop, Upgrades);
            initialized = true;
            SaveGame();
        }

        private T GetOrAddComponent<T>() where T : Component
        {
            T component = GetComponent<T>();
            if (component != null)
            {
                return component;
            }

            return gameObject.AddComponent<T>();
        }

        private SaveData CaptureSaveData()
        {
            return new SaveData
            {
                Money = Economy.Money,
                RepairSpeedLevel = Upgrades.RepairSpeedLevel,
                IncomeLevel = Upgrades.IncomeLevel,
                QueueCapacityLevel = Upgrades.QueueCapacityLevel,
                ServiceBaySlotsLevel = Upgrades.ServiceBaySlotsLevel,
                QueueCapacitySnapshot = Upgrades.QueueCapacity,
                ServiceBayCountSnapshot = Upgrades.ServiceBayCount,
                LastExitUtcTicks = DateTime.UtcNow.Ticks
            };
        }

        private void HandleOrderCompleted(CarOrder order, int reward)
        {
            SetMessage($"Completed {order.GetShortDescription()}: +{reward}.");
            SaveGame();
        }

        private void SetMessage(string message)
        {
            LastMessage = message;
            Debug.Log($"Garage Boss: {message}");
            MessageChanged?.Invoke(message);
        }
    }
}
