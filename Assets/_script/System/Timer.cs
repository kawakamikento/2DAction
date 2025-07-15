using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Timer : MonoBehaviour
{
    // ===== タイマー設定 =====
    public Text timerText;
    private float timeRemaining = 60f;
    private bool isTimerActive = true;
    private bool isWarningActive = false;

    // ===== 更新処理 =====
    void Update()
    {
        if (isTimerActive && !isWarningActive)
        {
            timeRemaining -= Time.deltaTime;

            int minutes = Mathf.FloorToInt(timeRemaining / 60);
            int seconds = Mathf.FloorToInt(timeRemaining % 60);

            string timerString = string.Format("{0:00}:{1:00}", minutes, seconds);
            timerText.text = timerString;

            if (timeRemaining <= 0f)
            {
                timeRemaining = 0f;
                isTimerActive = false;
                StartCoroutine(ShowWarning());
            }
        }
    }

    // ===== 警告表示コルーチン =====
    IEnumerator ShowWarning()
    {
        isWarningActive = true;
        timerText.text = "Warning!!";
        yield return new WaitForSeconds(3f);
        timerText.enabled = false;
        isTimerActive = false;
    }
}
