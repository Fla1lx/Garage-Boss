using System;
using GarageBoss.Config;
using GarageBoss.Economy;
using UnityEngine;

namespace GarageBoss.Save
{
    public sealed class OfflineIncomeCalculator
    {
        public OfflineIncomeResult Calculate(
            WorkshopBalanceConfig config,
            SaveData saveData,
            int serviceBayCount)
        {
            long nowTicks = DateTime.UtcNow.Ticks;
            if (config == null || saveData == null || saveData.LastExitUtcTicks <= 0 || saveData.LastExitUtcTicks > nowTicks)
            {
                return OfflineIncomeResult.Empty;
            }

            DateTime lastExitUtc = new DateTime(saveData.LastExitUtcTicks, DateTimeKind.Utc);
            double elapsedSeconds = Math.Max(0d, (DateTime.UtcNow - lastExitUtc).TotalSeconds);
            float cappedSeconds = Mathf.Min((float)elapsedSeconds, config.OfflineIncomeCapSeconds);

            if (cappedSeconds <= 1f)
            {
                return OfflineIncomeResult.Empty;
            }

            float repairSpeedMultiplier = 1f + saveData.RepairSpeedLevel * config.GetUpgradeDefinition(UpgradeType.RepairSpeed).EffectPerLevel;
            float incomeMultiplier = 1f + saveData.IncomeLevel * config.GetUpgradeDefinition(UpgradeType.Income).EffectPerLevel;
            float averageReward = config.GetAverageBaseReward() * config.GetAverageCarRewardMultiplier() * incomeMultiplier;
            float averageDuration = config.GetAverageBaseDuration() * config.GetAverageCarDurationMultiplier() / Mathf.Max(0.1f, repairSpeedMultiplier);
            float bayCount = Mathf.Max(1, serviceBayCount, saveData.ServiceBayCountSnapshot);
            float completedJobs = cappedSeconds / Mathf.Max(0.1f, averageDuration) * bayCount * config.OfflineEfficiency;
            int amount = Mathf.Max(0, Mathf.FloorToInt(completedJobs * averageReward));

            return new OfflineIncomeResult(amount, elapsedSeconds, cappedSeconds);
        }
    }

    public readonly struct OfflineIncomeResult
    {
        public static readonly OfflineIncomeResult Empty = new OfflineIncomeResult(0, 0d, 0f);

        public OfflineIncomeResult(int amount, double elapsedSeconds, float cappedSeconds)
        {
            Amount = amount;
            ElapsedSeconds = elapsedSeconds;
            CappedSeconds = cappedSeconds;
        }

        public int Amount { get; }
        public double ElapsedSeconds { get; }
        public float CappedSeconds { get; }
        public bool HasIncome => Amount > 0;
    }
}
