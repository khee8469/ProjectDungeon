using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class BossMonsterAtckSpin : MonsterState
{

    public override void Enter()
    {

        base.Enter();
        StartCoroutine(SpinRoutine());
    }

    IEnumerator SpinRoutine()
    {
        animClipName = "Attack 5";
        ChangeAnimation(animClipName);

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
        int count = 0;
        //ChangeAnimation()
        while (true)
        {
            if (controller.anim.GetCurrentAnimatorStateInfo(0).IsName(animClipName))
            {
                if (CurrentAnimIsFinish())
                {
                    count++;
                    if (count == 3)
                        break;
                    controller.anim.Play(animClipName, -1, 0);
                }
            }
            yield return null;
        }
        //ChangeAnimation()
        while(true)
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
        isTransition = true;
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
