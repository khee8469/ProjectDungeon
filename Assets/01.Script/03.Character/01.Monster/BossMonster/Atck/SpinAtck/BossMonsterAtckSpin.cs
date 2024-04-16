using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class BossMonsterAtckSpin : MonsterState
{
    [SerializeField] AudioClip spinClip;
    [SerializeField] AudioClip hitClip;
    [SerializeField] GameObject spinDust;
    Transform left;
    Transform right;
    Collider[] coll;
    [SerializeField] Vector3 atckScale;
    [SerializeField] ulong damage;
    [SerializeField] float chaseMultipleSpeed;
    [SerializeField] float lastMultipleSpee;
    [SerializeField] int atckDistance;
    ParticleSystem particle;
    public override void Enter()
    {
        Debug.Log("Two");
        if(coll == null)
        {
            coll = new Collider[1];
            BossMonsterController con = controller as BossMonsterController;
            if(con != null)
            {
                left = con.leftArm;
                right = con.rightArm;
            }
            particle = controller.CopyObj(spinDust)?.GetComponent<ParticleSystem>();
            particle.gameObject.transform.SetParent(controller.transform);
            particle.gameObject.transform.localScale = Vector3.one * 2;
        }
        base.Enter();
        StartMoveAgent();
        StartCoroutine(SpinRoutine());
        particle.gameObject.SetActive(true);
        particle.gameObject.transform.localPosition = Vector3.zero;
        particle?.Play();
    }
    public override void StartClip()
    {
        controller.audio.PlayOneShot(spinClip);
    }
    IEnumerator SearchRoad()
    {
        while (true)
        {
            if (controller.IsDeath == false)
                StartMoveAgent();
            yield return new WaitForSeconds(0.2f);
        }
    }
    Coroutine co;
    IEnumerator SpinRoutine()
    {
        animClipName = "Attack 5";
        ChangeAnimation(animClipName);
        float normalSpeed = controller.agent.speed;
        controller.agent.speed = normalSpeed * chaseMultipleSpeed;
        co = StartCoroutine(SearchRoad());
        while (true)
        {
            if (controller.anim.GetCurrentAnimatorStateInfo(0).IsName(animClipName))
            {
                if (CurrentAnimIsFinish())
                {
                    if(animClipName != "Attack 51")
                        animClipName = "Attack 51";
                    controller.anim.Play(animClipName, -1, 0);
                }
            }
            float distance = Vector3.Distance(controller.transform.position, controller.target.target.position);
            if (distance < atckDistance)
            {
                bool setDamage = false;
                controller.anim.Play(animClipName, -1, 0);
                while (true)
                {
                    Debug.Log("Two Last Chasing");
                    controller.agent.speed = normalSpeed * lastMultipleSpee;
                    if (setDamage == false)
                    {
                        setDamage = AtckCheck();
                        if (setDamage)
                        {
                            Debug.Log("АЁАн! : Two");
                            ClipOneShot(hitClip);
                        }
                    }
                    if (controller.anim.GetCurrentAnimatorStateInfo(0).IsName(animClipName))
                    {
                        if (CurrentAnimIsFinish())
                        {
                            StopCoroutine(co);
                            controller.audio.loop = false;
                            controller.audio.clip = null;
                            controller.agent.speed = normalSpeed;
                            isTransition = true;
                            particle.gameObject.SetActive(false);
                            yield break;
                        }

                    }
                    yield return null;
                }
            }
            yield return null;
        }
        
    }
    bool AtckCheck()
    {
        if(Physics.OverlapBoxNonAlloc(left.position, atckScale, coll, Quaternion.identity, controller.layer) > 0)
        {
            coll[0].GetComponent<IDamagable>().TakeDamage(damage);
            return true;
        }
        else if(Physics.OverlapBoxNonAlloc(right.position, atckScale, coll, Quaternion.identity, controller.layer) > 0)
        {
            coll[0].GetComponent<IDamagable>().TakeDamage(damage);
            return true;
        }
        return false;
    }
    public override void Transition()
    {
        base.Transition();
        if (isTransition)
            ChangeState(MonsterEnum.BaseState.Chase);
    }
    public override void ChangeState()
    {
        base.ChangeState();
        BossMonsterController con = controller as BossMonsterController;
        if (con != null)
        {
            StartCoroutine(con.SpinCoolTime());
        }
        ChangeState(MonsterEnum.BaseState.Chase);
    }
}
