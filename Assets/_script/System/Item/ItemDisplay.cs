using UnityEngine;
using UnityEngine.UI;

public class ItemDisplay : MonoBehaviour
{
    // ===== UI参照 =====
    public GameObject itemImage;
    public Image itemSprite;

    // ===== スプライト設定 =====
    [SerializeField] private Sprite[] itemSprites;

    // ===== 初期化処理 =====
    private void Start()
    {
        itemImage.SetActive(false);
    }

    // ===== アイテム表示処理 =====
    public void ItemSet(int itemId)
    {
        if (itemId >= 0 && itemId < itemSprites.Length)
        {
            itemSprite.sprite = itemSprites[itemId];
            itemImage.SetActive(true);
        }
        else
        {
            Debug.LogError("Invalid item ID: " + itemId);
        }
    }

    // ===== アイテム非表示処理 =====
    public void ItemDestroy()
    {
        itemSprite.sprite = null;
        itemImage.SetActive(false);
    }
}
