using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneManagerScript : Singleton<SceneManagerScript>
{
    private void Start()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SwitchScene(currentScene.name);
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

        SceneManager.LoadScene(SceneName);
    }
}
