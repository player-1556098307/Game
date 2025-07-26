using UnityEngine;

public class AttackTrigger : MonoBehaviour
{
    private FSM manager;
    public CharacterStats characterStats;
    private bool isCriticalHit; // ´æ´¢µ±Ç°¹¥»÷ÊÇ·ñ±©»÷
    private bool isEnemy;
    private void Awake()
    {
        manager = GetComponentInParent<FSM>();
        characterStats = GetComponentInParent<CharacterStats>();
        isEnemy = CheckIsEnemy(); ;
    }

    private bool CheckIsEnemy()
    {
        Transform current = transform;
        while (current != null)
        {
            if (current.CompareTag("Enemy"))
                return true;
            current = current.parent;
        }
        return false;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (isEnemy && other.CompareTag("Enemy"))
        {
            return;
        }

        if (other.CompareTag("Enemy"))
        {

            var enemyStats = other.GetComponent<CharacterStats>();
            if (enemyStats.CurrentHealth <= 0) return;
            if (enemyStats != null)
            {
                var damageResult = characterStats.attackData.CalculateDamage(isCriticalHit);
                if (characterStats.TakeDamage(enemyStats, damageResult.damage, damageResult.isCritical))
                {
                    Die(enemyStats);
                }
                var enemyFSM = other.GetComponent<FSM>();
                if (enemyFSM != null)
                {
                    if (enemyStats.CurrentHealth > 0)
                    {
                        enemyFSM.TransitionState(StateType.Hurt);
                    }
                    else
                    {
                        enemyFSM.TransitionState(StateType.Death);
                    }
                }
            }
        }

        if (other.CompareTag("Player"))
        {
            var playerStats = other.GetComponent<CharacterStats>();
            if (playerStats != null)
            {
                var damageResult = characterStats.attackData.CalculateDamage(isCriticalHit);
                if (characterStats.CurrentHealth <= 0) return;
                if (characterStats.TakeDamage(playerStats, damageResult.damage, damageResult.isCritical))
                {
                    Die(playerStats);
                }
            }
        }

    }
    public void SetCritical(bool isCritical)
    {
        this.isCriticalHit = isCritical;
    }


    private void Die(CharacterStats stats)
    {
        var fsm = stats.GetComponent<FSM>();
        if (fsm != null)
        {
            // ¹ÖÎïËÀÍöÂß¼­
            fsm.TransitionState(StateType.Death);
        }
    }
}