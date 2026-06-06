using System;
using GarageBoss.Economy;
using GarageBoss.Workshop;
using UnityEngine;

namespace GarageBoss.Config
{
    [CreateAssetMenu(fileName = "WorkshopBalanceConfig", menuName = "Garage Boss/Workshop Balance Config")]
    public sealed class WorkshopBalanceConfig : ScriptableObject
    {
        [SerializeField, Min(0)] private int startingMoney = 100;
        [SerializeField, Min(1)] private int initialQueueCapacity = 3;
        [SerializeField, Min(1)] private int initialServiceBayCount = 1;
        [SerializeField, Min(0.1f)] private float carSpawnInterval = 3f;
        [SerializeField, Min(60f)] private float offlineIncomeCapSeconds = 7200f;
        [SerializeField, Range(0f, 1f)] private float offlineEfficiency = 0.35f;

        [SerializeField] private WorkDefinition[] workDefinitions =
        {
            new WorkDefinition(WorkType.Wash, 20, 5f),
            new WorkDefinition(WorkType.TireChange, 40, 8f),
            new WorkDefinition(WorkType.OilChange, 55, 10f),
            new WorkDefinition(WorkType.EngineRepair, 120, 20f)
        };

        [SerializeField] private CarDefinition[] carDefinitions =
        {
            new CarDefinition(CarType.OldCar, 0.8f, 0.9f),
            new CarDefinition(CarType.Sedan, 1f, 1f),
            new CarDefinition(CarType.SportCar, 1.6f, 1.2f)
        };

        [SerializeField] private UpgradeDefinition[] upgradeDefinitions =
        {
            new UpgradeDefinition(UpgradeType.RepairSpeed, 80, 1.55f, 0.15f),
            new UpgradeDefinition(UpgradeType.Income, 100, 1.6f, 0.2f),
            new UpgradeDefinition(UpgradeType.QueueCapacity, 60, 1.45f, 1f),
            new UpgradeDefinition(UpgradeType.ServiceBaySlots, 250, 2f, 1f, 1)
        };

        public int StartingMoney => startingMoney;
        public int InitialQueueCapacity => initialQueueCapacity;
        public int InitialServiceBayCount => Mathf.Max(1, initialServiceBayCount);
        public float CarSpawnInterval => carSpawnInterval;
        public float OfflineIncomeCapSeconds => offlineIncomeCapSeconds;
        public float OfflineEfficiency => offlineEfficiency;

        public WorkDefinition GetWorkDefinition(WorkType workType)
        {
            if (workDefinitions != null)
            {
                for (int i = 0; i < workDefinitions.Length; i++)
                {
                    if (workDefinitions[i].WorkType == workType)
                    {
                        return workDefinitions[i];
                    }
                }
            }

            return WorkDefinition.DefaultFor(workType);
        }

        public CarDefinition GetCarDefinition(CarType carType)
        {
            if (carDefinitions != null)
            {
                for (int i = 0; i < carDefinitions.Length; i++)
                {
                    if (carDefinitions[i].CarType == carType)
                    {
                        return carDefinitions[i];
                    }
                }
            }

            return CarDefinition.DefaultFor(carType);
        }

        public UpgradeDefinition GetUpgradeDefinition(UpgradeType upgradeType)
        {
            if (upgradeDefinitions != null)
            {
                for (int i = 0; i < upgradeDefinitions.Length; i++)
                {
                    if (upgradeDefinitions[i].UpgradeType == upgradeType)
                    {
                        return upgradeDefinitions[i];
                    }
                }
            }

            return UpgradeDefinition.DefaultFor(upgradeType);
        }

        public float GetAverageBaseReward()
        {
            float total = 0f;
            int count = 0;

            foreach (WorkType workType in Enum.GetValues(typeof(WorkType)))
            {
                WorkDefinition work = GetWorkDefinition(workType);
                total += work.BaseReward;
                count++;
            }

            return count == 0 ? 1f : total / count;
        }

        public float GetAverageCarRewardMultiplier()
        {
            float total = 0f;
            int count = 0;

            foreach (CarType carType in Enum.GetValues(typeof(CarType)))
            {
                CarDefinition car = GetCarDefinition(carType);
                total += car.RewardMultiplier;
                count++;
            }

            return count == 0 ? 1f : Mathf.Max(0.1f, total / count);
        }

        public float GetAverageBaseDuration()
        {
            float total = 0f;
            int count = 0;

            foreach (WorkType workType in Enum.GetValues(typeof(WorkType)))
            {
                WorkDefinition work = GetWorkDefinition(workType);
                total += work.BaseDuration;
                count++;
            }

            return count == 0 ? 1f : Mathf.Max(0.1f, total / count);
        }

        public float GetAverageCarDurationMultiplier()
        {
            float total = 0f;
            int count = 0;

            foreach (CarType carType in Enum.GetValues(typeof(CarType)))
            {
                CarDefinition car = GetCarDefinition(carType);
                total += car.DurationMultiplier;
                count++;
            }

            return count == 0 ? 1f : Mathf.Max(0.1f, total / count);
        }
    }

    [Serializable]
    public struct WorkDefinition
    {
        [SerializeField] private WorkType workType;
        [SerializeField, Min(1)] private int baseReward;
        [SerializeField, Min(0.1f)] private float baseDuration;

        public WorkDefinition(WorkType workType, int baseReward, float baseDuration)
        {
            this.workType = workType;
            this.baseReward = baseReward;
            this.baseDuration = baseDuration;
        }

        public WorkType WorkType => workType;
        public int BaseReward => Mathf.Max(1, baseReward);
        public float BaseDuration => Mathf.Max(0.1f, baseDuration);

        public static WorkDefinition DefaultFor(WorkType workType)
        {
            switch (workType)
            {
                case WorkType.Wash:
                    return new WorkDefinition(workType, 20, 5f);
                case WorkType.TireChange:
                    return new WorkDefinition(workType, 40, 8f);
                case WorkType.OilChange:
                    return new WorkDefinition(workType, 55, 10f);
                case WorkType.EngineRepair:
                    return new WorkDefinition(workType, 120, 20f);
                default:
                    return new WorkDefinition(workType, 20, 5f);
            }
        }
    }

    [Serializable]
    public struct CarDefinition
    {
        [SerializeField] private CarType carType;
        [SerializeField, Min(0.1f)] private float rewardMultiplier;
        [SerializeField, Min(0.1f)] private float durationMultiplier;

        public CarDefinition(CarType carType, float rewardMultiplier, float durationMultiplier)
        {
            this.carType = carType;
            this.rewardMultiplier = rewardMultiplier;
            this.durationMultiplier = durationMultiplier;
        }

        public CarType CarType => carType;
        public float RewardMultiplier => Mathf.Max(0.1f, rewardMultiplier);
        public float DurationMultiplier => Mathf.Max(0.1f, durationMultiplier);

        public static CarDefinition DefaultFor(CarType carType)
        {
            switch (carType)
            {
                case CarType.OldCar:
                    return new CarDefinition(carType, 0.8f, 0.9f);
                case CarType.Sedan:
                    return new CarDefinition(carType, 1f, 1f);
                case CarType.SportCar:
                    return new CarDefinition(carType, 1.6f, 1.2f);
                default:
                    return new CarDefinition(carType, 1f, 1f);
            }
        }
    }

    [Serializable]
    public struct UpgradeDefinition
    {
        [SerializeField] private UpgradeType upgradeType;
        [SerializeField, Min(1)] private int baseCost;
        [SerializeField, Min(1f)] private float costMultiplier;
        [SerializeField, Min(0f)] private float effectPerLevel;
        [SerializeField, Min(0)] private int maxLevel;

        public UpgradeDefinition(UpgradeType upgradeType, int baseCost, float costMultiplier, float effectPerLevel, int maxLevel = 0)
        {
            this.upgradeType = upgradeType;
            this.baseCost = baseCost;
            this.costMultiplier = costMultiplier;
            this.effectPerLevel = effectPerLevel;
            this.maxLevel = maxLevel;
        }

        public UpgradeType UpgradeType => upgradeType;
        public int BaseCost => Mathf.Max(1, baseCost);
        public float CostMultiplier => Mathf.Max(1f, costMultiplier);
        public float EffectPerLevel => Mathf.Max(0f, effectPerLevel);
        public int MaxLevel => Mathf.Max(0, maxLevel);
        public bool HasMaxLevel => MaxLevel > 0;

        public static UpgradeDefinition DefaultFor(UpgradeType upgradeType)
        {
            switch (upgradeType)
            {
                case UpgradeType.RepairSpeed:
                    return new UpgradeDefinition(upgradeType, 80, 1.55f, 0.15f);
                case UpgradeType.Income:
                    return new UpgradeDefinition(upgradeType, 100, 1.6f, 0.2f);
                case UpgradeType.QueueCapacity:
                    return new UpgradeDefinition(upgradeType, 60, 1.45f, 1f);
                case UpgradeType.ServiceBaySlots:
                    return new UpgradeDefinition(upgradeType, 250, 2f, 1f, 1);
                default:
                    return new UpgradeDefinition(upgradeType, 80, 1.5f, 0.1f);
            }
        }
    }
}
