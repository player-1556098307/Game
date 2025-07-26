using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using System;

public enum StateType
{
    Idle,
    Patrol,
    Chase,
    Attack,
    Hurt,
    Death
}

[Serializable]
public class Parameter
{
    public float moveSpeed;
    public float chaseSpeed;
    public float idleTime;

    [Header("Patrol Settings")]
    public PatrolType patrolType = PatrolType.FixedPoints;
    public Transform[] partrolPoints; // ¹Ì¶¨Ñ²Âßµã
    public Transform patrolCenter; // Ô²ÐÎÑ²ÂßÖÐÐÄ
    public float patrolRadius = 5f; // Ñ²Âß°ë¾¶

    [Header("Chase Settings")]
    public float chaseRadius = 10f; // ×·»÷°ë¾¶
    public float  returnRadius = 15f; // Í£Ö¹×·»÷°ë¾¶

    [Header("AudioSettings")]
    public float footstepInterval = 1f;
    public float audioVolume = 1f;
    public AudioClip footstepSound;
    public AudioClip detectSound;
    public AudioClip attackSound;
    public AudioClip hurtSound;
    public AudioClip deathSound;

    public Animator animator;
}

public enum PatrolType
{
    FixedPoints,
    CircularArea
}

[RequireComponent(typeof(NavMeshAgent))]
public class FSM : MonoBehaviour,IEndGameObserver
{
    public GameObject RangeTrigger;

    public Parameter parameter;

    public IState currentState;

    public NavMeshAgent agent;

    public CharacterStats characterStats;

    public Dictionary<StateType,IState> states = new Dictionary<StateType, IState>();

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        parameter.animator = GetComponent<Animator>();
        characterStats = GetComponent<CharacterStats>();
    }

    void Start()
    {
        RangeTrigger.SetActive(false);

        states.Add(StateType.Idle, new IdleState(this));
        states.Add(StateType.Patrol, new PatrolState(this));
        states.Add(StateType.Chase, new ChaseState(this));
        states.Add(StateType.Attack, new AttackState(this));
        states.Add(StateType.Hurt, new HurtState(this));
        states.Add(StateType.Death, new DeathState(this));

        TransitionState(StateType.Idle);

        characterStats.characterData.currentHealth = characterStats.characterData.maxHealth;
        GameManager.Instance.AddObserver(this);
    }

    //void OnEnable()
    //{
    //    GameManager.Instance.AddObserver(this);
    //}

    void OnDisable()
    {
        if (!GameManager.IsInitialized) return;
        GameManager.Instance.RemoveObserver(this);
    }


    void Update()
    {
        currentState.OnUpdate();
    }

    public void TransitionState(StateType type)
    {
        if (currentState != null)
            currentState.OnExit();
        currentState = states[type];
        currentState.OnEnter();

    }

    public void FlipTo(Vector3 targetPosition, float rotationSpeed = 10f, bool ignoreYAxis = true)
    {
        Vector3 direction = targetPosition - transform.position;

        if (ignoreYAxis)
        {
            direction.y = 0;
        }

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                Time.deltaTime * rotationSpeed);
        }
    }


    void OnDrawGizmosSelected()
    {
        if (parameter == null) return; // ·ÀÖ¹±à¼­Ä£Ê½ÏÂ±¨´í

        // ÏÔÊ¾×·»÷°ë¾¶(ºìÉ«)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, parameter.chaseRadius);

        // ÏÔÊ¾·µ»Ø°ë¾¶(»ÆÉ«)
        Gizmos.color = Color.yellow;
        if (parameter.patrolCenter != null) // °²È«¼ì²é
        {
            Gizmos.DrawWireSphere(parameter.patrolCenter.position, parameter.returnRadius);
        }

        // ÏÔÊ¾¹¥»÷·¶Î§(ÂÌÉ«)
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 2f);
    }

    public void Attack()
    {
        RangeTrigger.SetActive(true);
    }

    public void AttackFinished()
    {
        RangeTrigger.SetActive(false);
    }

    public void EndNotify()
    {
        // »ñÊ¤¶¯»­
        // Í£Ö¹ÒÆ¶¯
        // Í£Ö¹agent

    }
}
