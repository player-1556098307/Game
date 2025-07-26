using UnityEngine;

public class AttackState : IState
{
    private FSM manager;
    private Parameter parameter;
    private Transform player;
    private bool isAttacking;

    private readonly int attackHash = Animator.StringToHash("Attack");

    public AttackState(FSM manager)
    {
        this.manager = manager;
        this.parameter = manager.parameter;
        this.player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    public void OnEnter()
    {
        if (manager == null)
        {
            Debug.LogError("AttackState: Manager is null!");
            return;
        }

        // 2. 检查 Agent 是否存在并安全停止
        if (manager.agent != null)
        {
            manager.agent.isStopped = true; // 停止移动
        }
        else
        {
            Debug.LogWarning("AttackState: NavMeshAgent missing on manager!");
        }

        // 3. 检查 EnemyAudioPlayer 和 attackSound
        if (parameter == null)
        {
            Debug.LogError("AttackState: AttackParameters not assigned!");
        }
        else if (parameter.attackSound == null)
        {
            Debug.LogWarning("AttackState: AttackSound clip is missing!");
        }
        else if (manager.TryGetComponent<EnemyAudioPlayer>(out var audioPlayer))
        {
            audioPlayer.PlaySound(parameter.attackSound, 1f);
        }
        else
        {
            Debug.LogWarning("AttackState: EnemyAudioPlayer component missing!");
        }

        // 4. 重置攻击状态
        isAttacking = false;
    }

    public void OnUpdate()
    {
        if (manager.characterStats.CurrentHealth <= 0)
        {
            manager.TransitionState(StateType.Death);
            return;
        }

        if (!isAttacking)
        {
            if (player == null)
            {
                manager.TransitionState(StateType.Idle);
                return;
            }

            manager.FlipTo(player.position);
            float distanceToPlayer = Vector3.Distance(manager.transform.position, player.position);

            if (distanceToPlayer > manager.characterStats.attackData.attackRange && distanceToPlayer <= parameter.chaseRadius)
            {
                manager.TransitionState(StateType.Chase);
                return;
            }

            if (distanceToPlayer > parameter.chaseRadius)
            {
                manager.TransitionState(StateType.Idle);
                return;
            }
        }

        manager.FlipTo(player.position);

        // 如果不在攻击过程中且满足攻击范围，开始新的攻击
        if (!isAttacking)
        {
            StartAttack();
        }

        // 如果正在攻击且动画播放完毕，结束这次攻击
        if (isAttacking && IsAttackAnimationFinished())
        {
            isAttacking = false;
        }
    }

    private void StartAttack()
    {
        isAttacking = true;
        if (parameter.animator != null)
        {
            parameter.animator.Play(attackHash, 0, 0f); // 从头开始播放动画
        }
    }

    private bool IsAttackAnimationFinished()
    {
        if (parameter.animator == null) return true;

        AnimatorStateInfo stateInfo = parameter.animator.GetCurrentAnimatorStateInfo(0);
        return stateInfo.IsName("Attack") && stateInfo.normalizedTime >= 1.0f; // 使用1.0确保动画完全结束
    }


    public void OnExit()
    {
        manager.agent.isStopped = false; // 恢复移动
    }
}