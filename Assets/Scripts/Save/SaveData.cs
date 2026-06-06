using System;
using UnityEngine;

namespace GarageBoss.Save
{
    [Serializable]
    public sealed class SaveData
    {
        public int Money;
        public int RepairSpeedLevel;
        public int IncomeLevel;
        public int QueueCapacityLevel;
        public int QueueCapacitySnapshot;
        public long LastExitUtcTicks;

        public static SaveData CreateNew(int startingMoney, int initialQueueCapacity)
        {
            return new SaveData
            {
                Money = Mathf.Max(0, startingMoney),
                QueueCapacitySnapshot = Mathf.Max(1, initialQueueCapacity),
                LastExitUtcTicks = 0
            };
        }

        public void Sanitize(int fallbackMoney, int fallbackQueueCapacity)
        {
            Money = Mathf.Max(0, Money);
            RepairSpeedLevel = Mathf.Max(0, RepairSpeedLevel);
            IncomeLevel = Mathf.Max(0, IncomeLevel);
            QueueCapacityLevel = Mathf.Max(0, QueueCapacityLevel);
            LastExitUtcTicks = Math.Max(0, LastExitUtcTicks);

            if (QueueCapacitySnapshot <= 0)
            {
                QueueCapacitySnapshot = Mathf.Max(1, fallbackQueueCapacity);
            }

            if (Money == 0 && LastExitUtcTicks == 0 && RepairSpeedLevel == 0 && IncomeLevel == 0 && QueueCapacityLevel == 0)
            {
                Money = Mathf.Max(0, fallbackMoney);
            }
        }
    }
}
