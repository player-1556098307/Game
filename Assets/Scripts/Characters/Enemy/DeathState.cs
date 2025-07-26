using UnityEngine;
using UnityEngine.AI;

public class DeathState : IState
{
    private FSM manager;
    private Parameter parameter;
    private AnimationEventReceiver eventReceiver;
    private NavMeshAgent agent;
    private Rigidbody rb;
    public DeathState(FSM manager)
    {
        this.manager = manager;
        this.parameter = manager.parameter;
        this.agent = manager.GetComponent<NavMeshAgent>();
        this.rb = manager.GetComponent<Rigidbody>();
    }

    public void OnEnter()
    {
        if (manager.TryGetComponent<EnemyAudioPlayer>(out var audioPlayer))
        {
            audioPlayer.PlaySound(parameter.deathSound, 1f);
        }

        // 禁用NavMeshAgent
        if (agent != null&&agent.isOnNavMesh)
        {
            agent.isStopped = true;  // 先停止
            agent.updatePosition = false;  // 停止更新位置
            agent.updateRotation = false;  // 停止更新旋转
            agent.enabled = false;  // 最后禁用
        }
        else if (agent != null)
        {
            // 如果不在NavMesh上，直接禁用
            agent.enabled = false;
        }

        // 处理刚体物理
        if (rb != null)
        {
            rb.isKinematic = false;  // 启用物理
            rb.velocity = Vector3.zero;  // 重置速度
            rb.constraints = RigidbodyConstraints.None;  // 移除所有约束
        }

        // 播放死亡动画
        parameter.animator.Play("Death");

        // 设置动画事件监听
        eventReceiver = manager.GetComponent<AnimationEventReceiver>();
        if (eventReceiver == null)
            eventReceiver = manager.gameObject.AddComponent<AnimationEventReceiver>();

        eventReceiver.OnAnimationFinished += OnDeathAnimationFinished;
    }

    public void OnUpdate()
    {

    }

    private void OnDeathAnimationFinished(string animationName)
    {
        if (animationName != "Death") return;

        // 清理事件监听
        if (eventReceiver != null)
            eventReceiver.OnAnimationFinished -= OnDeathAnimationFinished;

        // 禁用碰撞体
        Collider collider = manager.GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = false;
        }

        // 销毁对象（可添加延迟）
        if (manager != null && manager.gameObject != null)
            GameObject.Destroy(manager.gameObject);
    }

    public void OnExit()
    {
    }
}