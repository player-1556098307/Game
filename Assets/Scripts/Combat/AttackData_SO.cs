using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="New Attack",menuName ="Attack/Attack Data")]
public class AttackData_SO : ScriptableObject
{
    public float attackRange;
    public float skillRange;
    public float coolDown;
    public int minDamage;
    public int maxDamage;

    public float criticalMultiplier;
    public float criticalChance;

    public DamageResult CalculateDamage(bool forceCritical = false)
    {
        int baseDamage = Random.Range(minDamage, maxDamage + 1);

        bool isCritical = forceCritical || Random.value <= criticalChance;
        int finalDamage = isCritical ?
            Mathf.RoundToInt(baseDamage * criticalMultiplier) :
            baseDamage;

        return new DamageResult
        {
            damage = finalDamage,
            isCritical = isCritical
        };
    }

    // 伤害结果结构体
    public struct DamageResult
    {
        public int damage;
        public bool isCritical;
    }
}
