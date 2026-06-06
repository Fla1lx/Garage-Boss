using GarageBoss.Core;
using GarageBoss.Economy;
using GarageBoss.Workshop;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace GarageBoss.UI
{
    public sealed class UIManager : MonoBehaviour
    {
        [SerializeField] private Text moneyText;
        [SerializeField] private Text queueText;
        [SerializeField] private Text bayStatusText;
        [SerializeField] private Text messageText;
        [SerializeField] private Button sendCarButton;
        [SerializeField] private Button repairSpeedButton;
        [SerializeField] private Button incomeButton;
        [SerializeField] private Button queueCapacityButton;
        [SerializeField] private Button serviceBaySlotsButton;

        private GameManager gameManager;
        private EconomyManager economy;
        private CarQueueManager queue;
        private WorkshopManager workshop;
        private UpgradeManager upgrades;

        public void Initialize(
            GameManager manager,
            EconomyManager economyManager,
            CarQueueManager queueManager,
            WorkshopManager workshopManager,
            UpgradeManager upgradeManager)
        {
            gameManager = manager;
            economy = economyManager;
            queue = queueManager;
            workshop = workshopManager;
            upgrades = upgradeManager;

            EnsureDefaultInterface();
            BindButtons();
            Subscribe();
            Refresh();
            SetMessage(gameManager.LastMessage);
        }

        private void OnDestroy()
        {
            if (economy != null)
            {
                economy.MoneyChanged -= HandleMoneyChanged;
            }

            if (queue != null)
            {
                queue.QueueChanged -= Refresh;
            }

            if (workshop != null)
            {
                workshop.WorkshopChanged -= Refresh;
            }

            if (upgrades != null)
            {
                upgrades.UpgradeChanged -= HandleUpgradeChanged;
            }

            if (gameManager != null)
            {
                gameManager.MessageChanged -= SetMessage;
            }
        }

        private void BindButtons()
        {
            sendCarButton.onClick.RemoveAllListeners();
            repairSpeedButton.onClick.RemoveAllListeners();
            incomeButton.onClick.RemoveAllListeners();
            queueCapacityButton.onClick.RemoveAllListeners();
            serviceBaySlotsButton.onClick.RemoveAllListeners();

            sendCarButton.onClick.AddListener(() => gameManager.SendCarToBay());
            repairSpeedButton.onClick.AddListener(() => gameManager.PurchaseUpgrade(UpgradeType.RepairSpeed));
            incomeButton.onClick.AddListener(() => gameManager.PurchaseUpgrade(UpgradeType.Income));
            queueCapacityButton.onClick.AddListener(() => gameManager.PurchaseUpgrade(UpgradeType.QueueCapacity));
            serviceBaySlotsButton.onClick.AddListener(() => gameManager.PurchaseUpgrade(UpgradeType.ServiceBaySlots));
        }

        private void Subscribe()
        {
            economy.MoneyChanged += HandleMoneyChanged;
            queue.QueueChanged += Refresh;
            workshop.WorkshopChanged += Refresh;
            upgrades.UpgradeChanged += HandleUpgradeChanged;
            gameManager.MessageChanged += SetMessage;
        }

        private void HandleMoneyChanged(int money)
        {
            Refresh();
        }

        private void HandleUpgradeChanged(UpgradeType upgradeType)
        {
            Refresh();
        }

        private void Refresh()
        {
            if (moneyText == null || queueText == null || bayStatusText == null)
            {
                return;
            }

            moneyText.text = $"Money: {economy.Money}";
            queueText.text = queue.GetQueueSummary();
            bayStatusText.text = workshop.GetServiceBayStatusSummary();

            SetButtonText(repairSpeedButton, upgrades.GetUpgradeLabel(UpgradeType.RepairSpeed));
            SetButtonText(incomeButton, upgrades.GetUpgradeLabel(UpgradeType.Income));
            SetButtonText(queueCapacityButton, upgrades.GetUpgradeLabel(UpgradeType.QueueCapacity));
            SetButtonText(serviceBaySlotsButton, upgrades.GetUpgradeLabel(UpgradeType.ServiceBaySlots));

            sendCarButton.interactable = queue.HasOrders && workshop.HasFreeBay;
            repairSpeedButton.interactable = upgrades.CanPurchase(UpgradeType.RepairSpeed);
            incomeButton.interactable = upgrades.CanPurchase(UpgradeType.Income);
            queueCapacityButton.interactable = upgrades.CanPurchase(UpgradeType.QueueCapacity);
            serviceBaySlotsButton.interactable = upgrades.CanPurchase(UpgradeType.ServiceBaySlots);
        }

        private void SetMessage(string message)
        {
            if (messageText != null)
            {
                messageText.text = message;
            }
        }

        private void EnsureDefaultInterface()
        {
            EnsureEventSystem();

            if (moneyText != null &&
                queueText != null &&
                bayStatusText != null &&
                messageText != null &&
                sendCarButton != null &&
                repairSpeedButton != null &&
                incomeButton != null &&
                queueCapacityButton != null &&
                serviceBaySlotsButton != null)
            {
                return;
            }

            Canvas canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasObject = new GameObject("MVP Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                canvas = canvasObject.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            }

            ConfigureCanvas(canvas);

            Transform existingRoot = canvas.transform.Find("Garage Boss MVP UI");
            if (existingRoot != null)
            {
                Destroy(existingRoot.gameObject);
            }

            GameObject root = new GameObject("Garage Boss MVP UI", typeof(RectTransform), typeof(Image));
            root.transform.SetParent(canvas.transform, false);
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;
            root.GetComponent<Image>().color = new Color(0.08f, 0.09f, 0.1f, 0.86f);

            GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup));
            content.transform.SetParent(root.transform, false);
            RectTransform contentRect = content.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 0f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.offsetMin = new Vector2(48f, 72f);
            contentRect.offsetMax = new Vector2(-48f, -72f);

            VerticalLayoutGroup layout = content.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(24, 24, 24, 24);
            layout.spacing = 18f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            moneyText = CreateText("Money Text", content.transform, 44, FontStyle.Bold);
            queueText = CreateText("Queue Text", content.transform, 34, FontStyle.Normal);
            bayStatusText = CreateText("Bay Status Text", content.transform, 34, FontStyle.Normal);
            SetPreferredHeight(bayStatusText, 128f);
            messageText = CreateText("Message Text", content.transform, 30, FontStyle.Italic);
            sendCarButton = CreateButton("Send Car Button", content.transform, "Send Car To Bay");
            repairSpeedButton = CreateButton("Repair Speed Button", content.transform, "Repair Speed");
            incomeButton = CreateButton("Income Button", content.transform, "Income");
            queueCapacityButton = CreateButton("Queue Capacity Button", content.transform, "Queue Capacity");
            serviceBaySlotsButton = CreateButton("Service Bay Slots Button", content.transform, "Service Bays");
        }

        private static void EnsureEventSystem()
        {
            if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        private static void ConfigureCanvas(Canvas canvas)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler == null)
            {
                scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            }

            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;

            if (canvas.GetComponent<GraphicRaycaster>() == null)
            {
                canvas.gameObject.AddComponent<GraphicRaycaster>();
            }
        }

        private static Text CreateText(string name, Transform parent, int fontSize, FontStyle fontStyle)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(LayoutElement));
            textObject.transform.SetParent(parent, false);

            Text text = textObject.GetComponent<Text>();
            text.font = GetDefaultFont();
            text.fontSize = fontSize;
            text.fontStyle = fontStyle;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleLeft;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            LayoutElement layout = textObject.GetComponent<LayoutElement>();
            layout.minHeight = fontSize * 1.8f;
            layout.preferredHeight = fontSize * 2f;

            return text;
        }

        private static Button CreateButton(string name, Transform parent, string label)
        {
            GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            buttonObject.transform.SetParent(parent, false);

            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.95f, 0.72f, 0.24f, 1f);

            Button button = buttonObject.GetComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.95f, 0.72f, 0.24f, 1f);
            colors.highlightedColor = new Color(1f, 0.82f, 0.36f, 1f);
            colors.pressedColor = new Color(0.75f, 0.52f, 0.15f, 1f);
            colors.disabledColor = new Color(0.35f, 0.35f, 0.35f, 1f);
            button.colors = colors;

            LayoutElement layout = buttonObject.GetComponent<LayoutElement>();
            layout.minHeight = 106f;
            layout.preferredHeight = 120f;

            Text buttonText = CreateText("Label", buttonObject.transform, 28, FontStyle.Bold);
            buttonText.text = label;
            buttonText.color = new Color(0.08f, 0.08f, 0.08f, 1f);
            buttonText.alignment = TextAnchor.MiddleCenter;

            RectTransform labelRect = buttonText.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(16f, 8f);
            labelRect.offsetMax = new Vector2(-16f, -8f);

            LayoutElement labelLayout = buttonText.GetComponent<LayoutElement>();
            labelLayout.ignoreLayout = true;

            return button;
        }

        private static void SetButtonText(Button button, string text)
        {
            Text label = button.GetComponentInChildren<Text>();
            if (label != null)
            {
                label.text = text;
            }
        }

        private static void SetPreferredHeight(Text text, float preferredHeight)
        {
            LayoutElement layout = text.GetComponent<LayoutElement>();
            if (layout != null)
            {
                layout.minHeight = preferredHeight;
                layout.preferredHeight = preferredHeight;
            }
        }

        private static Font GetDefaultFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            return font;
        }
    }
}
