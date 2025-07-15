namespace Items
{
    // ===== アイテムカテゴリ =====
    public enum ItemCategory
    {
        Help,
        Attack
    }

    // ===== アイテム種類 =====
    public enum Item
    {
        // Help
        Heal,
        AutoShot,
        Invincible,

        // Attack
        Bomb,
        Tornado,
        Thunder
    }

    // ===== アイテムユーティリティ =====
    public static class ItemUtility
    {
        public static ItemCategory GetCategory(Item item)
        {
            return item switch
            {
                Item.Heal or Item.Invincible or Item.AutoShot => ItemCategory.Help,
                Item.Bomb or Item.Tornado or Item.Thunder => ItemCategory.Attack,
                _ => throw new System.ArgumentOutOfRangeException(nameof(item), $"未定義のアイテム: {item}")
            };
        }

        public static string GetDisplayName(Item item)
        {
            return item switch
            {
                Item.Heal => "回復薬",
                Item.Invincible => "無敵化",
                Item.AutoShot => "自動攻撃",
                Item.Bomb => "爆弾",
                Item.Tornado => "竜巻",
                Item.Thunder => "雷撃",
                _ => "不明なアイテム"
            };
        }
    }
}
