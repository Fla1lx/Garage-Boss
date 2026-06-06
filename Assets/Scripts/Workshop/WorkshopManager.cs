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
        public IReadOnlyList<ServiceBay> ServiceBays => serviceBays;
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
            LoadExistingServiceBays();
            SetUnlockedServiceBayCount(upgrades.ServiceBayCount);
            WorkshopChanged?.Invoke();
        }

        public void SetUnlockedServiceBayCount(int count)
        {
            int targetCount = Mathf.Max(1, count);

            while (serviceBays.Count < targetCount)
            {
                CreateServiceBay(serviceBays.Count);
            }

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

            List<string> statuses = new List<string>(serviceBays.Count);
            for (int i = 0; i < serviceBays.Count; i++)
            {
                statuses.Add(serviceBays[i].GetStatusText());
            }

            return string.Join("\n", statuses);
        }

        private void LoadExistingServiceBays()
        {
            ServiceBay[] existingBays = GetComponentsInChildren<ServiceBay>(true);

            serviceBays.Clear();
            for (int i = 0; i < existingBays.Length; i++)
            {
                RegisterServiceBay(existingBays[i], i);
            }
        }

        private void CreateServiceBay(int index)
        {
            GameObject bayObject = new GameObject($"Service Bay {index + 1}");
            bayObject.transform.SetParent(transform, false);
            RegisterServiceBay(bayObject.AddComponent<ServiceBay>(), index);
        }

        private void RegisterServiceBay(ServiceBay bay, int index)
        {
            bay.Initialize($"Service Bay {index + 1}", economy, upgrades);
            bay.StateChanged += HandleBayStateChanged;
            bay.OrderCompleted += HandleOrderCompleted;
            serviceBays.Add(bay);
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
