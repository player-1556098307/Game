using UnityEngine;

public class HurtState : IState
{
    private FSM manager;
    private Parameter parameter;

    public HurtState(FSM manager)
    {
        this.manager = manager;
        this.parameter = manager.parameter;
    }

    public void OnEnter()
    {
        if (manager.TryGetComponent<EnemyAudioPlayer>(out var audioPlayer))
        {
            audioPlayer.PlaySound(parameter.hurtSound, 1f);
        }

        parameter.animator.Play("Hurt");
        manager.agent.isStopped = true;

        // 注册动画事件接收器
        var animationEventReceiver = manager.GetComponent<AnimationEventReceiver>();
        if (animationEventReceiver == null)
        {
            animationEventReceiver = manager.gameObject.AddComponent<AnimationEventReceiver>();
        }
        animationEventReceiver.OnAnimationFinished += OnHurtAnimationFinished;
    }

    private void OnHurtAnimationFinished(string animationName)
    {
        if (animationName == "Hurt")
        {
            // 可以添加额外条件判断
            manager.TransitionState(StateType.Idle);
        }
    }

    public void OnUpdate()
    {
        if (manager.characterStats.CurrentHealth <= 0)
        {
            manager.TransitionState(StateType.Death);
        }
 
    }

    public void OnExit()
    {
        // 取消注册动画事件
        var animationEventReceiver = manager.GetComponent<AnimationEventReceiver>();
        if (animationEventReceiver != null)
        {
            animationEventReceiver.OnAnimationFinished -= OnHurtAnimationFinished;
        }

        manager.agent.isStopped = false;
    }
}