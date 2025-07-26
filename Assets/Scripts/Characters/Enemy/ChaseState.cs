using UnityEngine;

public class ChaseState : IState
{
    private FSM manager;
    private Parameter parameter;
    private Transform player;


    // 动画哈希
    private readonly int runHash = Animator.StringToHash("Run");
    private readonly int idleHash = Animator.StringToHash("Idle");

    public ChaseState(FSM manager)
    {
        this.manager = manager;
        this.parameter = manager.parameter;
        this.player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    public void OnEnter()
    {
        parameter.animator.Play(runHash);
        manager.agent.speed = parameter.chaseSpeed;
        manager.agent.isStopped = false;

   
        if (BGMManager.Instance != null)
        {
            BGMManager.Instance.RequestChaseBGM(this);
        }

      
    }

    public void OnUpdate()
    {

        if (manager.characterStats.CurrentHealth <= 0)
        {
            manager.TransitionState(StateType.Death);
            return;
        }

        if (player == null) return;

        // 持续追击玩家
        manager.agent.SetDestination(player.position);

        // 检查是否进入攻击范围
        float distanceToPlayer = Vector3.Distance(manager.transform.position, player.position);
        if (distanceToPlayer <= manager.characterStats.attackData.attackRange)
        {
            manager.TransitionState(StateType.Attack);
            return;
        }

        // 检查是否超出追击半径
        float distanceToCenter = Vector3.Distance(manager.transform.position, player.position);
        if (distanceToCenter > parameter.returnRadius)
        {
            manager.TransitionState(StateType.Idle);
            if (BGMManager.Instance != null)
            {
                BGMManager.Instance.ReleaseChaseBGM(this);
            }
            return;
        }

        // 面向玩家移动方向
        manager.FlipTo(player.position);
    }

    public void OnExit()
    {
        manager.agent.isStopped = true;
        parameter.animator.Play(idleHash);

       
    }
}