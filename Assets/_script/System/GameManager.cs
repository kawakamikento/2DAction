using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    // ===== 外部参照 =====
    [SerializeField] private MethodOfOperationController methodOf;

    // ===== 初期化処理 =====
    private void Start()
    {
        Screen.SetResolution(1920, 1080, false);
        methodOf = GetComponent<MethodOfOperationController>();
    }

    // ===== シーン移動・イベント制御 =====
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
