using UnityEngine;
using Items;

public static class ItemManager
{
    private static int Heal = 3;
    private static float AutoTime = 5f;

    public static void ProcessItem(int itemId, PlayerController player, Fire fire)
    {
        Item itemType = (Item)itemId;

        switch (itemType)
        {
            case Item.Heal:
                player.ProcessHeal(Heal);
                break;

            case Item.AutoShot:
                ProcessAutoShot(AutoTime);
                break;

            case Item.Bomb:
                ProcessBomb();
                break;

            default:
                Debug.LogWarning($"未実装のアイテム: {itemType}");
                break;
        }
    }

    private static void ProcessAutoShot(float AutoTime)
    {
        // AutoShot処理
    }

    private static void ProcessBomb()
    {
        // Bomb処理
    }
}