using UnityEngine;

public class GameClearController : MonoBehaviour
{
    private bool isGameClear = false;
    void Start()
    {
        
    }

    void Update()
    {
        if (isGameClear)
            return;
    }
}
