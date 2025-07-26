using UnityEngine.AI;
using UnityEngine;

public class PatrolState : IState
{
    private FSM manager;
    private Parameter parameter;
    private Transform patrolCenter;
    private Transform player;
    private Vector3 currentTargetPosition;

    // 动画状态哈希（性能优化）
    private readonly int walkHash = Animator.StringToHash("Walk");
    private readonly int idleHash = Animator.StringToHash("Idle");

    public PatrolState(FSM manager)
    {
        this.manager = manager;
        this.parameter = manager.parameter;
        this.player = GameObject.FindGameObjectWithTag("Player")?.transform;
        // 初始化NavMeshAgent设置
        if (manager.agent != null)
        {
            manager.agent.speed = parameter.moveSpeed;
            manager.agent.angularSpeed = 360f; // 旋转速度
            manager.agent.stoppingDistance = 0.1f;
            manager.agent.autoBraking = true;
        }
    
    }

    public void OnEnter()
    {
        if (!ValidateComponents()) return;

        patrolCenter = parameter.patrolCenter;

        // 设置初始目标点
        currentTargetPosition = GetRandomPointInPatrolRadius();
        manager.agent.isStopped = false;
        manager.agent.SetDestination(currentTargetPosition);

        // 播放动画
        parameter.animator.Play(walkHash);
    }

    public void OnUpdate()
    {
        if (manager.characterStats.CurrentHealth <= 0)
        {
            manager.TransitionState(StateType.Death);
            return;
        }

        if (patrolCenter == null || manager.agent == null) return;

        // 检查是否到达目标点
        if (!manager.agent.pathPending &&
            manager.agent.remainingDistance <= manager.agent.stoppingDistance)
        {
            if (!manager.agent.hasPath || manager.agent.velocity.sqrMagnitude == 0f)
            {
                // 直接切换到闲置状态
                manager.TransitionState(StateType.Idle);
                return; 
            }
        }

        // 移动时面向目标方向
        if (manager.agent.velocity.sqrMagnitude > 0.01f)
        {
            manager.FlipTo(manager.agent.steeringTarget);
        }
        CheckPlayerInChaseRange();
    }

    public void OnExit()
    {
        if (manager.agent != null)
        {
            manager.agent.isStopped = true;
        }
        parameter.animator.Play(idleHash);
    }

    private Vector3 GetRandomPointInPatrolRadius()
    {
        if (patrolCenter == null) return manager.transform.position;

        Vector2 randomCircle = UnityEngine.Random.insideUnitCircle * parameter.patrolRadius;
        Vector3 randomPoint = patrolCenter.position + new Vector3(randomCircle.x, 0, randomCircle.y);

        if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, parameter.patrolRadius, NavMesh.AllAreas))
        {
            return hit.position;
        }

        return randomPoint;
    }

    private bool ValidateComponents()
    {
        if (parameter == null)
        {
            Debug.LogError("Parameter is null in PatrolState");
            return false;
        }

        if (parameter.animator == null)
        {
            Debug.LogError("Animator is null in PatrolState");
            return false;
        }

        if (manager.agent == null)
        {
            Debug.LogError("NavMeshAgent is null in PatrolState");
            return false;
        }

        return true;
    }

    private void CheckPlayerInChaseRange()
    {
        if (player != null)
        {
            float distanceToPlayer = Vector3.Distance(
                manager.transform.position,
                player.position);

            if (distanceToPlayer <= parameter.chaseRadius)
            {
                if (manager.TryGetComponent<EnemyAudioPlayer>(out var audioPlayer))
                {
                    audioPlayer.PlaySound(parameter.detectSound, 1f);
                }
                manager.TransitionState(StateType.Chase);
            }
        }
    }
}