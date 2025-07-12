using UnityEngine;
using static UnityEngine.Object;
using Items;

public static class ItemManager
{
    private static int Heal = 3;
    private static float AutoTime = 5f;

    public static void ProcessItem(int itemId, PlayerController player)
    {
        Item itemType = (Item)itemId;

        switch (itemType)
        {
            case Item.Heal:
                player.ProcessHeal(Heal);
                AudioManager.Instance.SEPlay("Heal");
                break;

            case Item.AutoShot:
                player.isAutoShooting = true;
                player.autoShotEndTime = Time.time + AutoTime;
                player.autoTime = AutoTime;
                AudioManager.Instance.SEPlay("AutoShot");
                break;

            case Item.Bomb:
                ProcessBomb();
                break;

            default:
                Debug.LogWarning($"未実装のアイテム: {itemType}");
                break;
        }
    }

    private static void ProcessBomb()
    {
        // Bomb処理
    }
}