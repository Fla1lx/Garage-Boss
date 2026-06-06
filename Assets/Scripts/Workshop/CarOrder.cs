using UnityEngine;

namespace GarageBoss.Workshop
{
    public sealed class CarOrder
    {
        private static int nextId = 1;

        public CarOrder(CarType carType, WorkType workType, int baseReward, float baseDuration)
        {
            Id = nextId++;
            CarType = carType;
            WorkType = workType;
            BaseReward = Mathf.Max(1, baseReward);
            BaseDuration = Mathf.Max(0.1f, baseDuration);
            Status = OrderStatus.Waiting;
            RemainingRepairTime = BaseDuration;
        }

        public int Id { get; }
        public CarType CarType { get; }
        public WorkType WorkType { get; }
        public int BaseReward { get; }
        public float BaseDuration { get; }
        public OrderStatus Status { get; private set; }
        public float RemainingRepairTime { get; private set; }

        public void StartService(float adjustedDuration)
        {
            Status = OrderStatus.InService;
            RemainingRepairTime = Mathf.Max(0.1f, adjustedDuration);
        }

        public bool Tick(float deltaTime)
        {
            if (Status != OrderStatus.InService)
            {
                return false;
            }

            RemainingRepairTime = Mathf.Max(0f, RemainingRepairTime - Mathf.Max(0f, deltaTime));
            if (RemainingRepairTime > 0f)
            {
                return false;
            }

            Complete();
            return true;
        }

        public void Complete()
        {
            Status = OrderStatus.Completed;
            RemainingRepairTime = 0f;
        }

        public int GetAdjustedReward(float incomeMultiplier)
        {
            return Mathf.Max(1, Mathf.RoundToInt(BaseReward * Mathf.Max(0.1f, incomeMultiplier)));
        }

        public float GetAdjustedDuration(float repairSpeedMultiplier)
        {
            return Mathf.Max(0.1f, BaseDuration / Mathf.Max(0.1f, repairSpeedMultiplier));
        }

        public string GetShortDescription()
        {
            return $"{CarType} / {WorkType}";
        }
    }
}
