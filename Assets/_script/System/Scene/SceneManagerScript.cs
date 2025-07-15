using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneManagerScript : Singleton<SceneManagerScript>
{
    private float audioIntervel = 10f;
    private float nextTime;
    private Action onSceneLoad;
    private void Start()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SwitchScene(currentScene.name);
    }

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
