using System;
using GarageBoss.Config;
using GarageBoss.Save;
using UnityEngine;

namespace GarageBoss.Economy
{
    public sealed class UpgradeManager : MonoBehaviour
    {
        private WorkshopBalanceConfig config;
        private EconomyManager economy;

        public event Action<UpgradeType> UpgradeChanged;

        public int RepairSpeedLevel { get; private set; }
        public int IncomeLevel { get; private set; }
        public int QueueCapacityLevel { get; private set; }
        public int ServiceBaySlotsLevel { get; private set; }

        public float RepairSpeedMultiplier => 1f + RepairSpeedLevel * GetDefinition(UpgradeType.RepairSpeed).EffectPerLevel;
        public float IncomeMultiplier => 1f + IncomeLevel * GetDefinition(UpgradeType.Income).EffectPerLevel;
        public int QueueCapacity => Mathf.Max(1, config.InitialQueueCapacity + Mathf.RoundToInt(QueueCapacityLevel * GetDefinition(UpgradeType.QueueCapacity).EffectPerLevel));
        public int ServiceBayCount => Mathf.Max(1, config.InitialServiceBayCount + Mathf.RoundToInt(ServiceBaySlotsLevel * GetDefinition(UpgradeType.ServiceBaySlots).EffectPerLevel));

        public void Initialize(WorkshopBalanceConfig balanceConfig, EconomyManager economyManager, SaveData saveData)
        {
            config = balanceConfig;
            economy = economyManager;
            RepairSpeedLevel = Mathf.Max(0, saveData.RepairSpeedLevel);
            IncomeLevel = Mathf.Max(0, saveData.IncomeLevel);
            QueueCapacityLevel = Mathf.Max(0, saveData.QueueCapacityLevel);
            ServiceBaySlotsLevel = Mathf.Max(0, saveData.ServiceBaySlotsLevel);
            UpgradeChanged?.Invoke(UpgradeType.RepairSpeed);
            UpgradeChanged?.Invoke(UpgradeType.Income);
            UpgradeChanged?.Invoke(UpgradeType.QueueCapacity);
            UpgradeChanged?.Invoke(UpgradeType.ServiceBaySlots);
        }

        public int GetLevel(UpgradeType upgradeType)
        {
            switch (upgradeType)
            {
                case UpgradeType.RepairSpeed:
                    return RepairSpeedLevel;
                case UpgradeType.Income:
                    return IncomeLevel;
                case UpgradeType.QueueCapacity:
                    return QueueCapacityLevel;
                case UpgradeType.ServiceBaySlots:
                    return ServiceBaySlotsLevel;
                default:
                    return 0;
            }
        }

        public int GetNextCost(UpgradeType upgradeType)
        {
            UpgradeDefinition definition = GetDefinition(upgradeType);
            int level = GetLevel(upgradeType);
            float cost = definition.BaseCost * Mathf.Pow(definition.CostMultiplier, level);
            return Mathf.Max(1, Mathf.RoundToInt(cost));
        }

        public bool CanPurchase(UpgradeType upgradeType)
        {
            return economy != null && !IsMaxLevel(upgradeType) && economy.CanAfford(GetNextCost(upgradeType));
        }

        public bool TryPurchase(UpgradeType upgradeType)
        {
            if (IsMaxLevel(upgradeType))
            {
                return false;
            }

            int cost = GetNextCost(upgradeType);
            if (economy == null || !economy.TrySpend(cost))
            {
                return false;
            }

            switch (upgradeType)
            {
                case UpgradeType.RepairSpeed:
                    RepairSpeedLevel++;
                    break;
                case UpgradeType.Income:
                    IncomeLevel++;
                    break;
                case UpgradeType.QueueCapacity:
                    QueueCapacityLevel++;
                    break;
                case UpgradeType.ServiceBaySlots:
                    ServiceBaySlotsLevel++;
                    break;
            }

            UpgradeChanged?.Invoke(upgradeType);
            return true;
        }

        public string GetUpgradeLabel(UpgradeType upgradeType)
        {
            switch (upgradeType)
            {
                case UpgradeType.RepairSpeed:
                    return $"Repair Speed Lv {RepairSpeedLevel} | Cost {GetNextCost(upgradeType)} | x{RepairSpeedMultiplier:0.00}";
                case UpgradeType.Income:
                    return $"Income Lv {IncomeLevel} | Cost {GetNextCost(upgradeType)} | x{IncomeMultiplier:0.00}";
                case UpgradeType.QueueCapacity:
                    return $"Queue Capacity Lv {QueueCapacityLevel} | Cost {GetNextCost(upgradeType)} | {QueueCapacity} slots";
                case UpgradeType.ServiceBaySlots:
                    if (IsMaxLevel(upgradeType))
                    {
                        return $"Service Bays Lv {ServiceBaySlotsLevel} | Max | {ServiceBayCount} bays";
                    }

                    return $"Service Bays Lv {ServiceBaySlotsLevel} | Cost {GetNextCost(upgradeType)} | {ServiceBayCount + 1} bays";
                default:
                    return $"{upgradeType} | Cost {GetNextCost(upgradeType)}";
            }
        }

        public bool IsMaxLevel(UpgradeType upgradeType)
        {
            UpgradeDefinition definition = GetDefinition(upgradeType);
            return definition.HasMaxLevel && GetLevel(upgradeType) >= definition.MaxLevel;
        }

        private UpgradeDefinition GetDefinition(UpgradeType upgradeType)
        {
            if (config == null)
            {
                return UpgradeDefinition.DefaultFor(upgradeType);
            }

            return config.GetUpgradeDefinition(upgradeType);
        }
    }
}
