using UnityEngine;
using Items;

public static class ItemManager
{
    // ===== アイテム効果パラメータ =====
    private static int Heal = 3;
    private static float AutoTime = 5f;

    // ===== アイテム使用処理 =====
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

    // ===== ボム処理（仮） =====
    private static void ProcessBomb()
    {
        // Bomb処理
    }
}
