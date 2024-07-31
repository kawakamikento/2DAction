using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game;

public class GameManager : MonoBehaviour
{
    public GameObject Player;
    public PlayerController playercontroller;
    public EnemySpawner enemySpawner;
    public Enemy_01 enemies_01;
    public Enemy_02 enemies_02;
    public BossEnemy bossenemy;
    public GameOverController gameOverController;
    public GameClearController gameClearController;
    public MethodOfOperationController methodOf;
    public int Heal = 3;
    public int BombDamege = 1;
    public int ThunderStop = 3;

    private void Start()
    {
        playercontroller = GetComponent<PlayerController>();
    }

    public void OnPlayerDestroyed()
    {
        gameOverController = GetComponent<GameOverController>();
        gameOverController.GameOver();
    }

    public void OnBossEnemyDestroyed()
    {
        gameClearController = GetComponent<GameClearController>();
        gameClearController.GameClear();
    }

    public void OnGameStartDestroyed()
    {
        methodOf = GetComponent<MethodOfOperationController>();
        methodOf.MethodOfOprerationPause();
    }

    public void ProcessItem(int itemId)
    {
        switch (itemId)
        {
            case 1:
                if(playercontroller.playerInfo.hp <= 10)
                {
                    Debug.Log("Heal");
                    playercontroller.playerInfo.hp += Heal;
                    Debug.Log("Player HP:" + playercontroller.playerInfo.hp);
                }
                else
                {
                    Debug.Log("HPが満タン");
                }
                break;

            /*case 2:
                Debug.Log("Invincible");
                break;*/

            case 2:
                Debug.Log("Auto_Shot");
                playercontroller.GetComponent<Shooting>().EnableHoming(5f);
                break;
            /*case 4:
                List<Enemy_01> enemies_01_to_damage = enemySpawner.GetEnemies_01();
                List<Enemy_02> enemies_02_to_damage = enemySpawner.GetEnemies_02();
                foreach (Enemy_01 enemy in enemies_01_to_damage)
                {
                    enemy.enemy_01.hp -= (int)BombDamege;
                    Debug.Log("Enemy_01 HP:" + enemies_01.enemy_01.hp);
                }

                foreach (Enemy_02 enemy in enemies_02_to_damage)
                {
                    enemy.enemy_02.hp -= (int)BombDamege;
                    Debug.Log("Enemy_02 HP:" + enemies_02.enemy_02.hp);
                }

                if (bossenemy != null)
                {
                    bossenemy.BossInfo.hp -= (int)BombDamege;
                    Debug.Log("Boss HP:" + bossenemy.BossInfo.hp);
                }
                Debug.Log("Bomb!");
                break;

            case 5:
                Debug.Log("Tornado!");
                break;

            case 6:
                Debug.Log("Thunder!");
                break;

            default:
                Debug.Log("Unknown item ID");
                break;*/
        }
    }
}