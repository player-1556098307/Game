using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;
using UnityEngine.AI;


public class PlayerController : MonoBehaviour
{
    public GameObject RangeTrigger;
    private NavMeshAgent agent;

    private Animator anim;
    private CharacterStats characterStats;

    private GameObject attackTarget;
    private float lastAttackTime;

    private bool isAttacking = false;
    private bool isCriticalHit = false;

    [SerializeField]
    private AudioClip attckSound1;
    [SerializeField]
    private AudioClip attckSound2;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        characterStats = GetComponent<CharacterStats>();
    }

    private void OnEnable()
    {
        MouseManager.Instance.OnMouseClicked += MoveToTarget;
        MouseManager.Instance.OnEnemyClicked += EventAttack;
        GameManager.Instance.RigisterPlayer(characterStats);
    }

    void Start()
    {
        characterStats.characterData.currentHealth = characterStats.characterData.maxHealth;
        RangeTrigger.SetActive(false);
     
        SaveManager.Instance.LoadPlayerData();
    }



    void Update()
    {
        if(characterStats.CurrentHealth <=0)
        {
            GameManager.Instance.NotifyObservers();
        }

        SwitchAnimation();

        lastAttackTime -= Time.deltaTime;
    }

    private void OnDisable()
    {
        if (!MouseManager.IsInitialized) return;
        MouseManager.Instance.OnMouseClicked -= MoveToTarget;
        MouseManager.Instance.OnEnemyClicked-= EventAttack;
    }

    private void OnDestroy()
    {
        // 确保取消所有事件订阅
        if (MouseManager.Instance != null)
        {
            MouseManager.Instance.OnMouseClicked -= MoveToTarget;
            MouseManager.Instance.OnEnemyClicked -= EventAttack;
        }
        StopAllCoroutines();
    }



    private void SwitchAnimation()
    {
        anim.SetFloat("Speed", agent.velocity.sqrMagnitude);
    }

    public void MoveToTarget(Vector3 target)
    {
        if (isAttacking) return;

        StopAllCoroutines();
        agent.isStopped = false;
        agent.destination = target;
    }

    private void EventAttack(GameObject target)
    {
        if (isAttacking) return;

        if (target != null)
        {
            attackTarget = target;
            StartCoroutine(MoveToAttackTarget());
        }
    }

    IEnumerator MoveToAttackTarget()
    {
        if (attackTarget == null) yield break;

        agent.isStopped = false;

        transform.LookAt(attackTarget.transform);
        while (Vector3.Distance(attackTarget.transform.position, transform.position) > characterStats.attackData.attackRange)
        {
            if (attackTarget == null) yield break;
            agent.destination = attackTarget.transform.position;
            yield return null;
        }
        if (attackTarget == null) yield break;
        agent.isStopped = true;
        //Attack

        if (lastAttackTime < 0)
        {
            isAttacking = true;
            // 在攻击前计算是否暴击
            isCriticalHit = UnityEngine.Random.value <= characterStats.attackData.criticalChance;
            anim.SetBool("Critical", isCriticalHit); // 设置暴击布尔值
            var audioPlayer = GetComponent<PlayerAudioPlayer>();

            if (audioPlayer != null) // 添加空检查
            {
                audioPlayer.PlaySound(isCriticalHit ? attckSound1 : attckSound2, 1f);
            }

            anim.SetTrigger("Attack");
            // 重置冷却
            lastAttackTime = characterStats.attackData.coolDown;
        }
    }
 

    public void Attack()
    {
        RangeTrigger.SetActive(true);
        // 获取攻击触发器并设置暴击信息
        var attackTrigger = RangeTrigger.GetComponent<AttackTrigger>();
        if (attackTrigger != null)
        {
            attackTrigger.SetCritical(isCriticalHit);
        }
    }

    public void AttackFinished()
    {
        RangeTrigger.SetActive(false);
        isAttacking = false; // 解除攻击锁定
        anim.SetBool("Critical", false);
    }
}
