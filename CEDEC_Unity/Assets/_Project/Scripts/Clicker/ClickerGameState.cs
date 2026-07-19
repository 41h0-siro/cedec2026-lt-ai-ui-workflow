using System;

namespace CedecClicker
{
    /// <summary>
    /// おにぎりクリッカーのゲーム状態。Unity APIに依存しないプレーンなC#クラス。
    /// </summary>
    public class ClickerGameState
    {
        private readonly int[] _ownedCounts = new int[UpgradeCatalog.All.Count];

        public double Onigiri { get; private set; }
        public double TotalMade { get; private set; }
        public double OnigiriPerClick => 1;

        public int GetOwnedCount(int upgradeIndex) => _ownedCounts[upgradeIndex];

        public double OnigiriPerSecond
        {
            get
            {
                double total = 0;
                for (int i = 0; i < _ownedCounts.Length; i++)
                {
                    total += UpgradeCatalog.All[i].OnigiriPerSecond * _ownedCounts[i];
                }
                return total;
            }
        }

        public double GetCurrentCost(int upgradeIndex)
        {
            UpgradeDefinition definition = UpgradeCatalog.All[upgradeIndex];
            double multiplier = Math.Pow(UpgradeCatalog.CostGrowthRate, _ownedCounts[upgradeIndex]);
            return Math.Ceiling(definition.BaseCost * multiplier);
        }

        public void Click()
        {
            Onigiri += OnigiriPerClick;
            TotalMade += OnigiriPerClick;
        }

        public void Tick(double deltaSeconds)
        {
            if (deltaSeconds <= 0) return;
            double made = OnigiriPerSecond * deltaSeconds;
            Onigiri += made;
            TotalMade += made;
        }

        public bool CanBuy(int upgradeIndex) => Onigiri >= GetCurrentCost(upgradeIndex);

        public bool TryBuy(int upgradeIndex)
        {
            double cost = GetCurrentCost(upgradeIndex);
            if (Onigiri < cost) return false;
            Onigiri -= cost;
            _ownedCounts[upgradeIndex]++;
            return true;
        }
    }
}
