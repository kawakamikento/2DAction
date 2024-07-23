using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameOverController : MonoBehaviour
{
    private bool isGameOver = false;
    public PlayerController player;

    private void Start()
    {
        player = GetComponent<PlayerController>();
        if(player == null)
        {
            enabled = false;
            return;
        }
    }

    void Update()
    {
        if (isGameOver)
            return;



        if (player.playerInfo.hp <= 0)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        gameoverOptions gmover = new gameoverOptions();
        GameOverUI.Show(gmover);

        Time.timeScale = 0f;
        isGameOver = true;
    }
}
