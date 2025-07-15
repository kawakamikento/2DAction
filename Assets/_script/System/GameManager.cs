using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private MethodOfOperationController methodOf;

    private void Start()
    {
        Screen.SetResolution(1920, 1080, false);
        methodOf = GetComponent<MethodOfOperationController>();
    }

    //シーン移動・ダイアログ
    public void OnPlayerDestroyed()
    {
        SceneManagerScript.Instance.SwitchScene("GameOverScene");
    }

    public void OnBossEnemyDestroyed()
    {
        SceneManagerScript.Instance.SwitchScene("GameClearScene");
    }

    public void OnGameStart()
    {
        methodOf.MethodOfOprerationPause();
    }

    public void EndGame()
    {
        Application.Quit();
    }
}