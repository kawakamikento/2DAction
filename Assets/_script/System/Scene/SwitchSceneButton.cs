using UnityEngine;

public class SwitchSceneButton : MonoBehaviour
{
    // ===== シーン名指定 =====
    public string SceneName;

    // ===== ボタンクリック処理 =====
    public void Start_Click()
    {
        SceneManagerScript.Instance.SwitchScene(SceneName);        
    }
}
