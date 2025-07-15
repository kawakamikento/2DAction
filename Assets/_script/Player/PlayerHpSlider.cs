using UnityEngine;
using UnityEngine.UI;
using Characters;

public class PlayerHpSlider : MonoBehaviour
{
    // ===== 内部変数 =====
    private Slider slider;
    private Player targetStatus;
    private int maxHP;

    // ===== 初期設定処理 =====
    public void SetHpSlider(Player playerStatus)
    {
        slider = GetComponent<Slider>();
        targetStatus = playerStatus;

        maxHP = playerStatus.HP;
        slider.maxValue = maxHP;
        slider.value = targetStatus.HP;
    }

    // ===== HP更新処理 =====
    public void UpdateHP()
    {
        if (targetStatus != null && slider != null)
        {
            slider.value = targetStatus.HP;
        }
    }
}
