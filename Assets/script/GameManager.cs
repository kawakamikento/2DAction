using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game;

public class GameManager : MonoBehaviour
{
    
    private bool DSPlayer = false;

    public void OnPlayerDestroyed()
    {
        Debug.Log("time!");
        DSPlayer = true;
    }

    private void Update()
    {
        if(DSPlayer == true)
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
