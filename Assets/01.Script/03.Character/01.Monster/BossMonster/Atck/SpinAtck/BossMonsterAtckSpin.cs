using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class BossMonsterAtckSpin : MonsterState
{
    Transform left;
    Transform right;
    Collider[] coll;
    [SerializeField] Vector3 atckScale;
    [SerializeField] ulong damage;
    [SerializeField] float chaseMultipleSpeed;
    [SerializeField] float lastMultipleSpee;
    [SerializeField] int atckDistance;
    Vector3 targetPos;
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
        }
        targetPos = controller.target.position;
        base.Enter();
        StartCoroutine(SpinRoutine());
        
    }

    IEnumerator SpinRoutine()
    {
        animClipName = "Attack 5";
        ChangeAnimation(animClipName);
        float normalSpeed = controller.agent.speed;
        controller.agent.speed = chaseMultipleSpeed;

        while (true)
        {
            if (controller.anim.GetCurrentAnimatorStateInfo(0).IsName(animClipName))
            {
                if (CurrentAnimIsFinish())
                {
                    bool setDamage = false;

                    controller.anim.Play(animClipName, -1, 0);
                    while (Vector3.Distance(controller.transform.position, targetPos) < atckDistance)
                    {
                        Debug.Log("Two Last Chasing");
                        controller.agent.speed = lastMultipleSpee;
                        if (setDamage == false)
                        {
                            setDamage = AtckCheck();
                            if(setDamage)
                                Debug.Log("АЁАн! : Two");
                        }
                        
                        if (controller.anim.GetCurrentAnimatorStateInfo(0).IsName(animClipName))
                        {
                            if (CurrentAnimIsFinish())
                            {
                                controller.agent.speed = normalSpeed;

                                isTransition = true;
                                yield break;
                            }

                        }
                        yield return null;
                    }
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
