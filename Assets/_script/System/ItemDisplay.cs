using UnityEngine;
using UnityEngine.UI;

public class ItemDisplay : MonoBehaviour
{
    public GameObject itemPanel; // アイテム表示用のパネル
    public Image itemImage; // アイテムの画像を表示するImageコンポーネント

    [SerializeField] private Sprite[] itemSprites; // アイテムのスプライトの配列

    private void Start()
    {
        itemPanel.SetActive(false); // 初期状態では非表示
    }

    public void ItemSet(int itemId)
    {
        if (itemId >= 0 && itemId < itemSprites.Length)
        {
            itemImage.sprite = itemSprites[itemId];
            itemPanel.SetActive(true); // パネルを表示
        }
        else
        {
            Debug.LogError("Invalid item ID: " + itemId);
        }
    }

    public void ItemDestroy()
    {
        itemPanel.SetActive(false); // パネルを非表示
    }
}
