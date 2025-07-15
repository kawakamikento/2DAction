using UnityEngine;

public class GameEndButton : MonoBehaviour
{
    public void OnDownButton()
    {
        GameManager.Instance.EndGame();
    }
}
