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
    [SerializeField] int damage;
    [SerializeField] float chaseSpeed;
    [SerializeField] float lastSpeed;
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
        while (true)
        {
            if (controller.anim.GetCurrentAnimatorStateInfo(0).IsName(animClipName))
            {
                if (CurrentAnimIsFinish())
                {
                    break;
                }
            }
            yield return null;
        }
        controller.agent.speed = chaseSpeed;
        //ChangeAnimation()
        while (Vector3.Distance(controller.transform.position, targetPos) < atckDistance)
        {
            if (controller.anim.GetCurrentAnimatorStateInfo(0).IsName(animClipName))
            {

                if (CurrentAnimIsFinish())
                {
                    controller.anim.Play(animClipName, -1, 0);
                }

            }
            yield return null;
        }
        //ChangeAnimation()
        controller.agent.speed = lastSpeed;
        bool setDamage = false;
        while (true)
        {
            if (controller.anim.GetCurrentAnimatorStateInfo(0).IsName(animClipName))
            {
                if (setDamage == false)
                    setDamage = AtckCheck();
                else if (CurrentAnimIsFinish())
                    break;
            }
            yield return null;
        }
        controller.agent.speed = normalSpeed;
        isTransition = true;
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
