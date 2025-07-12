using UnityEngine;
using UnityEngine.SceneManagement;
using Characters;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private MethodOfOperationController methodOf;

    private void Start()
    {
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

    public void OnGameStartDestroyed()
    {
        methodOf.MethodOfOprerationPause();
    }
}