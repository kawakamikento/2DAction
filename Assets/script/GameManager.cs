using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private bool DSPlayer = false;
    private bool UseItem = false;

    public void UsingItem(int itemId)
    {
        Debug.Log("アイテムを使用します: " + itemId);
        AttackItems attackItems = FindObjectOfType<AttackItems>();
        UseItem = true;
        if (attackItems != null)
        {
            attackItems.ProcessItem(itemId);
        }
    }

    public bool IsUsingItem()
    {
        return UseItem;
    }

    public void OnPlayerDestroyed()
    {
        Debug.Log("time!");
        DSPlayer = true;
    }

    private void Update()
    {
        if (DSPlayer == true)
        {
            Debug.Log("GameOver");
            Time.timeScale = 0f;
        }
    }

    public bool IsPlayerDestroyed()
    {
        return DSPlayer;
    }
}
