using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Characters;

public class GameManager : MonoBehaviour
{
    //名前
    private GameManager gameManager;
    public PlayerController playerCOntroller;
    public EnemySpawner enemySpawner;
    public Enemy_01 enemies_01;
    public Enemy_02 enemies_02;
    public BossEnemy bossenemy;

    public GameObject Player;　//プレイヤー本体

    //SE等
    private AudioSource audioSource;
    public AudioClip SetItem;
    public AudioClip UseItem_00;
    public AudioClip UseItem_01;
    public AudioClip JoinsBoss;
    public AudioClip Hit;

    //シーン移動・ダイアログ
    //public GameOverController gameOverController;
    //public GameClearController gameClearController;
    public MethodOfOperationController methodOf;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        //playercontrol = Player.GetComponent<PlayerControl>();
        audioSource = GetComponent<AudioSource>();
    }

    //シーン移動・ダイアログ
    public void OnPlayerDestroyed()
    {
        SceneManager.LoadScene("GameOver_Scene");
    }
    
    public void OnBossEnemyDestroyed()
    {
        SceneManager.LoadScene("GameClear_Scene");
    }

    public void OnGameStartDestroyed()
    {
        methodOf = GetComponent<MethodOfOperationController>();
        methodOf.MethodOfOprerationPause();
    }

    //BGM・SE
    public void SetItemSound()
    {
        audioSource.PlayOneShot(SetItem);
    }

    public void JoinsBoss_SE()
    {
        audioSource.PlayOneShot(JoinsBoss);
    }

    public void Hit_SE()
    {
        audioSource.PlayOneShot(Hit);
    }
}