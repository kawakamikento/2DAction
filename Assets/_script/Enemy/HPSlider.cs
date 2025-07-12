using Characters;
using UnityEngine;
using UnityEngine.UI;

public class HPSlider : MonoBehaviour
{
    private Slider slider;
    private EnemyStatus targetStatus;
    private int maxHP;

    public void SetHpSlider(EnemyStatus enemyStatus)
    {
        slider = GetComponent<Slider>();
        targetStatus = enemyStatus;

        maxHP = enemyStatus.HP;
        slider.maxValue = maxHP;
        slider.value = targetStatus.HP;
    }

    public void UpdateHP()
    {
        if (targetStatus != null && slider != null)
        {
            slider.value = targetStatus.HP;
        }
    }
}
