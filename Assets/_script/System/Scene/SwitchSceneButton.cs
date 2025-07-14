using UnityEngine;
using UnityEngine.UI;

public class SwitchSceneButton : MonoBehaviour
{
    public string SceneName;

    public void Start_Click()
    {
        SceneManagerScript.Instance.SwitchScene(SceneName);        
    }
}
