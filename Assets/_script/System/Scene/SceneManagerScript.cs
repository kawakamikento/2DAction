using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerScript : Singleton<SceneManagerScript>
{
    // ===== タイマー設定 =====
    private float audioIntervel = 10f;
    private float nextTime;

    // ===== コールバック管理 =====
    private Action onSceneLoad;

    // ===== 初期化処理 =====
    private void Start()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SwitchScene(currentScene.name);
    }

    // ===== 更新処理（StartScene用） =====
    private void Update()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        if (currentScene.name != "StartScene") return;

        if (Time.time >= nextTime)
        {
            AudioManager.Instance.SEPlay("BossEnemy");
            nextTime = Time.time + audioIntervel;
        }
    }

    // ===== シーン切り替え処理 =====
    public void SwitchScene(string SceneName)
    {
        switch (SceneName)
        {
            case "StartScene":
                AudioManager.Instance.BGMPlay("Start");
                break;

            case "GameScene":
                AudioManager.Instance.BGMPlay("Game");
                GameManager.Instance.OnGameStart();
                break;

            case "GameOverScene":
                AudioManager.Instance.BGMPlay("GameOver");
                break;

            case "GameClearScene":
                AudioManager.Instance.BGMPlay("GameClear");
                break;

            default:
                Debug.LogWarning($"シーン名が登録されていません");
                break;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene(SceneName);
    }

    // ===== シーンロード後処理 =====
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        onSceneLoad?.Invoke();

        if (scene.name == "StartScene")
        {
            AudioManager.Instance.SEPlay("BossEnemy");
        }

        if (scene.name == "GameScene")
        {
            GameManager.Instance.OnGameStart();
        }

        onSceneLoad = null;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
