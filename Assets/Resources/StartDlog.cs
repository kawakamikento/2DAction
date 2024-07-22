using UnityEngine;
using UnityEngine.UI;

public class StartDlogOption
{
    public System.Action StartDelegete;
    public System.Action CloseDelegete;
    public string StartBtnName;
    public string CloseBtnName;
}

public class StartDlog : ViewController
{
    private static string prefabName = "Canvas_Start";
    private static GameObject prefab = null;

    [SerializeField] Text StartBtnText;
    [SerializeField] Text CloseBtnText;

    StartDlogOption option;

    public static StartDlog Show(StartDlogOption opt)
    {
        if(prefab == null)
        {
            prefab = Resources.Load(prefabName) as GameObject;
        }

        GameObject obj = Instantiate(prefab) as GameObject;
        StartDlog Dlog = obj.GetComponent<StartDlog>();

        Dlog.UpdateContent(opt);
        return Dlog;
    }

    void UpdateContent(StartDlogOption opt)
    {
        option = opt;
        StartBtnText.text = option.StartBtnName;
        CloseBtnText.text = option.CloseBtnName;
    }

    public void OnTapStart()
    {
        option.StartDelegete.Invoke();
        Destroy(gameObject);
    }

    public void OnTapClose()
    {
        option.CloseDelegete.Invoke();
        Destroy(gameObject);
    }
}
