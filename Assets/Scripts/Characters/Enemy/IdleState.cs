using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleState : IState
{
    private FSM manager;
    private Parameter parameter;
    private Transform player;

    private float timer;

    public IdleState(FSM manager)
    {
        this.manager = manager;
        this.parameter = manager.parameter;
        this.player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    public void OnEnter()
    {
        timer = 0;
        parameter.animator.Play("Idle");
        manager.agent.isStopped = true;
    }

    public void OnUpdate()
    {
        if (manager.characterStats.CurrentHealth <= 0)
        {
            manager.TransitionState(StateType.Death);
            return;
        }

        timer += Time.deltaTime;

        if(timer>=parameter.idleTime)
        {
            manager.TransitionState(StateType.Patrol);
        }
        CheckPlayerInChaseRange();
    }

    public void OnExit()
    {
        manager.agent.isStopped = false;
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
