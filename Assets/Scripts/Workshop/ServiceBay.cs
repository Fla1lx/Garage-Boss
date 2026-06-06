using System;
using GarageBoss.Economy;
using UnityEngine;

namespace GarageBoss.Workshop
{
    public sealed class ServiceBay : MonoBehaviour
    {
        private EconomyManager economy;
        private UpgradeManager upgrades;
        private string bayDisplayName;

        public event Action StateChanged;
        public event Action<CarOrder, int> OrderCompleted;

        public CarOrder CurrentOrder { get; private set; }
        public bool IsFree => CurrentOrder == null;

        public void Initialize(string displayName, EconomyManager economyManager, UpgradeManager upgradeManager)
        {
            bayDisplayName = string.IsNullOrWhiteSpace(displayName) ? "Service Bay" : displayName;
            economy = economyManager;
            upgrades = upgradeManager;
            StateChanged?.Invoke();
        }

        private void Update()
        {
            if (CurrentOrder == null)
            {
                return;
            }

            if (CurrentOrder.Tick(Time.deltaTime))
            {
                CompleteCurrentOrder();
                return;
            }

            StateChanged?.Invoke();
        }

        public bool TryAssignOrder(CarOrder order)
        {
            if (order == null || !IsFree)
            {
                return false;
            }

            CurrentOrder = order;
            float duration = order.GetAdjustedDuration(upgrades.RepairSpeedMultiplier);
            CurrentOrder.StartService(duration);
            StateChanged?.Invoke();
            return true;
        }

        public string GetStatusText()
        {
            if (CurrentOrder == null)
            {
                return $"{bayDisplayName}: Free";
            }

            return $"{bayDisplayName}: {CurrentOrder.GetShortDescription()} | {CurrentOrder.RemainingRepairTime:0.0}s";
        }

        private void CompleteCurrentOrder()
        {
            CarOrder completedOrder = CurrentOrder;
            int reward = completedOrder.GetAdjustedReward(upgrades.IncomeMultiplier);
            economy.AddMoney(reward);
            CurrentOrder = null;
            OrderCompleted?.Invoke(completedOrder, reward);
            StateChanged?.Invoke();
        }
    }
}
