using UnityEditor.Recorder;
using UnityEngine;
using UnityEngine.UI;

public class ItemDisplay : MonoBehaviour
{
    public GameObject itemImage;
    public Image itemSprite;

    [SerializeField] private Sprite[] itemSprites;

    private void Start()
    {
        itemImage.SetActive(false);
    }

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

    public void ItemDestroy()
    {
        itemSprite.sprite = null;
        itemImage.SetActive(false);
    }
}
