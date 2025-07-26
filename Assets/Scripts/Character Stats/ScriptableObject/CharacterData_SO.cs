using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="New Data",menuName = "Character Stats/Data")]
public class CharacterData_SO :ScriptableObject
{
    [Header("Stats Info")]
    public int maxHealth;
    public int currentHealth;
    public int baseDefence;
    public int currentDefence;


    [Header("kill")]
    public int killPoint;

    [Header("level")]
    public int currentLevel;
    public int maxLevel;
    public int baseExp;
    public int currentExp;
    public float levelBuff;
    public float levelMultiplier
    {
        get { return 1+(currentLevel-1)*levelBuff; }
    }
    public void UpdateExp(int point)
    {
        currentExp += point;
        while (currentExp >= baseExp && currentLevel < maxLevel)
        {
            LevelUp(); // 循环处理连续升级
        }
    }

    private void LevelUp()
    {
        currentLevel = Mathf.Clamp(currentLevel+1,0,maxLevel);
        currentExp -= baseExp; 
        baseExp = (int)(baseExp * levelMultiplier);
        maxHealth  = (int)(maxHealth*levelMultiplier);
        currentHealth = maxHealth;


        baseDefence += 2;

    }
}
