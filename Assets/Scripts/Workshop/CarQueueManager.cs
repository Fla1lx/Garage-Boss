using System;
using System.Collections.Generic;
using GarageBoss.Config;
using UnityEngine;

namespace GarageBoss.Workshop
{
    public sealed class CarQueueManager : MonoBehaviour
    {
        private static readonly CarType[] CarTypes = (CarType[])Enum.GetValues(typeof(CarType));
        private static readonly WorkType[] WorkTypes = (WorkType[])Enum.GetValues(typeof(WorkType));

        private readonly Queue<CarOrder> orders = new Queue<CarOrder>();
        private WorkshopBalanceConfig config;
        private float spawnTimer;
        private bool initialized;

        public event Action QueueChanged;

        public int Count => orders.Count;
        public int MaxCapacity { get; private set; } = 1;
        public bool HasOrders => orders.Count > 0;
        public bool HasSpace => orders.Count < MaxCapacity;

        public void Initialize(WorkshopBalanceConfig balanceConfig, int maxCapacity)
        {
            config = balanceConfig;
            MaxCapacity = Mathf.Max(1, maxCapacity);
            spawnTimer = 0f;
            initialized = true;
            PrimeQueue();
        }

        private void Update()
        {
            if (!initialized || config == null || !HasSpace)
            {
                return;
            }

            spawnTimer -= Time.deltaTime;
            if (spawnTimer > 0f)
            {
                return;
            }

            EnqueueOrder(CreateRandomOrder());
            spawnTimer = config.CarSpawnInterval;
        }

        public void SetMaxCapacity(int capacity)
        {
            MaxCapacity = Mathf.Max(1, capacity);
            QueueChanged?.Invoke();
        }

        public bool TryPeekNextOrder(out CarOrder order)
        {
            if (orders.Count == 0)
            {
                order = null;
                return false;
            }

            order = orders.Peek();
            return true;
        }

        public bool TryDequeueNextOrder(out CarOrder order)
        {
            if (orders.Count == 0)
            {
                order = null;
                return false;
            }

            order = orders.Dequeue();
            QueueChanged?.Invoke();
            return true;
        }

        public string GetQueueSummary()
        {
            if (orders.Count == 0)
            {
                return "Queue: 0";
            }

            CarOrder next = orders.Peek();
            return $"Queue: {orders.Count}/{MaxCapacity} | Next: {next.GetShortDescription()}";
        }

        private void PrimeQueue()
        {
            int targetCount = Mathf.Min(MaxCapacity, 2);
            while (orders.Count < targetCount)
            {
                EnqueueOrder(CreateRandomOrder());
            }

            QueueChanged?.Invoke();
        }

        private void EnqueueOrder(CarOrder order)
        {
            if (order == null || !HasSpace)
            {
                return;
            }

            orders.Enqueue(order);
            QueueChanged?.Invoke();
        }

        private CarOrder CreateRandomOrder()
        {
            CarType carType = CarTypes[UnityEngine.Random.Range(0, CarTypes.Length)];
            WorkType workType = WorkTypes[UnityEngine.Random.Range(0, WorkTypes.Length)];
            WorkDefinition workDefinition = config.GetWorkDefinition(workType);
            CarDefinition carDefinition = config.GetCarDefinition(carType);
            int reward = Mathf.RoundToInt(workDefinition.BaseReward * carDefinition.RewardMultiplier);
            float duration = workDefinition.BaseDuration * carDefinition.DurationMultiplier;

            return new CarOrder(carType, workType, reward, duration);
        }
    }
}
