using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleHUD : MonoBehaviour
{

    public Text nameText;
    public Text lvlText;
    public Slider hpSlider;

    public void SetupHUD(Unit unit)
    {
        nameText.text = unit.unitName;
        lvlText.text = "Lvl " + unit.unitLevel;
        hpSlider.maxValue = unit.unitMaxHP;
        hpSlider.value = unit.unitCurrentHP;
    }

    public void SetHP(int hp)
    {
        hpSlider.value = hp;
    }

}
