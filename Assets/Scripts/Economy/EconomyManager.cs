using System;
using UnityEngine;

namespace GarageBoss.Economy
{
    public sealed class EconomyManager : MonoBehaviour
    {
        private int money;

        public event Action<int> MoneyChanged;

        public int Money => money;

        public void Initialize(int initialMoney)
        {
            money = Mathf.Max(0, initialMoney);
            MoneyChanged?.Invoke(money);
        }

        public bool CanAfford(int amount)
        {
            return money >= Mathf.Max(0, amount);
        }

        public bool TrySpend(int amount)
        {
            amount = Mathf.Max(0, amount);
            if (!CanAfford(amount))
            {
                return false;
            }

            money -= amount;
            MoneyChanged?.Invoke(money);
            return true;
        }

        public void AddMoney(int amount)
        {
            amount = Mathf.Max(0, amount);
            if (amount == 0)
            {
                return;
            }

            money += amount;
            MoneyChanged?.Invoke(money);
        }
    }
}
