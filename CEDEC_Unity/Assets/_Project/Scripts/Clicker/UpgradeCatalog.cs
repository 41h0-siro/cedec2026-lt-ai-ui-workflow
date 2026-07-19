using System.Collections.Generic;

namespace CedecClicker
{
    public readonly struct UpgradeDefinition
    {
        public readonly string Id;
        public readonly string DisplayName;
        public readonly string Emoji;
        public readonly double BaseCost;
        public readonly double OnigiriPerSecond;

        public UpgradeDefinition(string id, string displayName, string emoji, double baseCost, double onigiriPerSecond)
        {
            Id = id;
            DisplayName = displayName;
            Emoji = emoji;
            BaseCost = baseCost;
            OnigiriPerSecond = onigiriPerSecond;
        }
    }

    public static class UpgradeCatalog
    {
        // 購入するたびにコストが15%ずつ上がる（クリッカー系の定番レート）
        public const double CostGrowthRate = 1.15;

        public static readonly IReadOnlyList<UpgradeDefinition> All = new[]
        {
            new UpgradeDefinition("hand", "自動にぎり手", "🤲", 15, 0.5),
            new UpgradeDefinition("cooker", "炊飯器", "🍚", 100, 4),
            new UpgradeDefinition("factory", "おにぎり工場", "🏭", 1100, 25),
            new UpgradeDefinition("portal", "異次元米蔵", "🌌", 12000, 150),
        };
    }
}
