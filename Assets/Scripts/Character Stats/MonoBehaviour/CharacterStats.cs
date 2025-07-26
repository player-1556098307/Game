using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class CharacterStats : MonoBehaviour
{
    public event Action<int, int> UpdateHealthBarOnAttack;

    public CharacterData_SO templateData;

    public CharacterData_SO characterData;

    public AttackData_SO attackData;

    private void Awake()
    {
        if (templateData != null)
            characterData = Instantiate(templateData);
    }

    #region Read from Data_SO
    public int MaxHealth
    {
        get 
        { 
            if(characterData != null)
                return characterData.maxHealth; 
            else
                return 0;
        }
        set 
        {
            characterData.maxHealth = value; 
        }
    }

    public int CurrentHealth
    {
        get
        {
            if (characterData != null)
                return characterData.currentHealth;
            else
                return 0;
        }
        set
        {
            characterData.currentHealth = value;
        }
    }

    public int BaseDefence
    {
        get
        {
            if (characterData != null)
                return characterData.baseDefence;
            else
                return 0;
        }
        set
        {
            characterData.baseDefence = value;
        }
    }
    #endregion

    #region Character Combat
    public bool TakeDamage(CharacterStats targetStats, int damage, bool isCritical)
    {

        // 计算最终伤害（考虑防御等）
        int finalDamage = CalculateFinalDamage(damage, targetStats.BaseDefence);

        // 应用伤害
        targetStats.CurrentHealth = Mathf.Max(targetStats.CurrentHealth - finalDamage, 0);

        // 显示伤害数字
        // DamagePopupManager.Instance.ShowDamage(finalDamage, targetStats.transform.position, isCritical);

        // 更新血量ui
        targetStats.UpdateHealthBarOnAttack?.Invoke(targetStats.CurrentHealth, targetStats.MaxHealth);

        // 更新经验值
        if (targetStats.CurrentHealth <= 0)
        {
            characterData.UpdateExp(targetStats.characterData.killPoint);
        }


        // 检查是否死亡
        return targetStats.CurrentHealth == 0;
    }



    private int CalculateFinalDamage(int rawDamage, int targetDefense)
    {
        float k = 30f; // 半衰常数
        float damageReduction = targetDefense / (targetDefense + k);
        return Mathf.Max(1, (int)(rawDamage * (1f - damageReduction)));
    }
    #endregion
}
