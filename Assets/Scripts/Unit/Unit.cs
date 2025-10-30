using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour
{
    public string unitName;
    public int unitLevel;
    public int unitMaxHP, unitCurrentHP, damage;

    public bool TakeDamage(int dmg)
    {
        unitCurrentHP -= dmg;

        if(unitCurrentHP <= 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void Heal(int amount)
    {
        unitCurrentHP += amount;
        if(unitCurrentHP > unitMaxHP)
        {
            unitCurrentHP = unitMaxHP;
        }
    }
    
}
