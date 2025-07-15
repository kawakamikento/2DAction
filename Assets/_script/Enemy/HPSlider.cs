using Characters;
using UnityEngine;
using UnityEngine.UI;

public class HPSlider : MonoBehaviour
{
    // ===== 内部変数 =====
    private Slider slider;
    private EnemyStatus targetStatus;
    private int maxHP;

    // ===== 初期設定処理 =====
    public void SetHpSlider(EnemyStatus enemyStatus)
    {
        slider = GetComponent<Slider>();
        targetStatus = enemyStatus;

        maxHP = enemyStatus.HP;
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
