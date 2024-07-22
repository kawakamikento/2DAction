using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenDlog : MonoBehaviour
{
    public void OnTapOpen()
    {
        StartDlogOption op = new StartDlogOption();
        op.StartBtnName = "スタート！！";
        op.CloseBtnName = "閉じる";

        op.StartDelegete = () =>
        {
            Debug.Log("----> START");
        };

        op.CloseDelegete = () =>
        {
            Debug.Log("-----> CLOSE");
        };

        StartDlog.Show(op);
    }
}
