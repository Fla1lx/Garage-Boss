using System;
using System.Collections.Generic;
using GarageBoss.Config;
using GarageBoss.Economy;
using UnityEngine;

namespace GarageBoss.Workshop
{
    public sealed class WorkshopManager : MonoBehaviour
    {
        private readonly List<ServiceBay> serviceBays = new List<ServiceBay>();
        private CarQueueManager queueManager;
        private EconomyManager economy;
        private UpgradeManager upgrades;

        public event Action WorkshopChanged;
        public event Action<CarOrder, int> OrderCompleted;

        public int ServiceBayCount => serviceBays.Count;
        public bool HasFreeBay => GetFreeBay() != null;

        public void Initialize(
            WorkshopBalanceConfig config,
            CarQueueManager carQueueManager,
            EconomyManager economyManager,
            UpgradeManager upgradeManager)
        {
            queueManager = carQueueManager;
            economy = economyManager;
            upgrades = upgradeManager;
            EnsureServiceBays();
            WorkshopChanged?.Invoke();
        }

        public bool TrySendNextCarToFreeBay()
        {
            ServiceBay freeBay = GetFreeBay();
            if (freeBay == null || queueManager == null || !queueManager.TryPeekNextOrder(out CarOrder nextOrder))
            {
                return false;
            }

            if (!freeBay.TryAssignOrder(nextOrder))
            {
                return false;
            }

            queueManager.TryDequeueNextOrder(out _);
            WorkshopChanged?.Invoke();
            return true;
        }

        public string GetServiceBayStatusSummary()
        {
            if (serviceBays.Count == 0)
            {
                return "Service Bay: Missing";
            }

            return serviceBays[0].GetStatusText();
        }

        private void EnsureServiceBays()
        {
            ServiceBay[] existingBays = GetComponentsInChildren<ServiceBay>(true);

            if (existingBays.Length == 0)
            {
                GameObject bayObject = new GameObject("Service Bay 1");
                bayObject.transform.SetParent(transform, false);
                existingBays = new[] { bayObject.AddComponent<ServiceBay>() };
            }

            serviceBays.Clear();
            for (int i = 0; i < existingBays.Length; i++)
            {
                ServiceBay bay = existingBays[i];
                bay.Initialize($"Service Bay {i + 1}", economy, upgrades);
                bay.StateChanged += HandleBayStateChanged;
                bay.OrderCompleted += HandleOrderCompleted;
                serviceBays.Add(bay);
            }
        }

        private ServiceBay GetFreeBay()
        {
            for (int i = 0; i < serviceBays.Count; i++)
            {
                if (serviceBays[i].IsFree)
                {
                    return serviceBays[i];
                }
            }

            return null;
        }

        private void HandleBayStateChanged()
        {
            WorkshopChanged?.Invoke();
        }

        private void HandleOrderCompleted(CarOrder order, int reward)
        {
            OrderCompleted?.Invoke(order, reward);
            WorkshopChanged?.Invoke();
        }
    }
}
