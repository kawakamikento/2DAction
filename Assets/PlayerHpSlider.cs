using UnityEngine;
using UnityEngine.UI;
using Characters;

public class PlayerHpSlider : MonoBehaviour
{
    private Slider slider;
    private Player targetStatus;
    private int maxHP;

    public void SetHpSlider(Player playerStatus)
    {
        slider = GetComponent<Slider>();
        targetStatus = playerStatus;

        maxHP = playerStatus.HP;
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
