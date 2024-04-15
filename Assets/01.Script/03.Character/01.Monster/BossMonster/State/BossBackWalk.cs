using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossBackWalk : MonsterState
{
    [SerializeField] AudioClip clip;
    [Range(10,2)]
    [SerializeField] float backSpeed;
    [Range(1,0)]
    [SerializeField] float stopTime;
    public override void Enter()
    {
        base.Enter();
        controller.rigid.velocity = Vector3.forward * -backSpeed;
    }

    public override void EnterAnimation()
    {
        base.EnterAnimation();
        ChangeAnimation("Dodge",0);
    }
    public override void StartClip()
    {
        base.StartClip();
        ClipOneShot(clip);
    }
    public override void Update()
    {
        base.Update();

        if(controller.anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= stopTime)
        {
            controller.rigid.velocity = Vector3.zero;
        }
        else
        {
            controller.rigid.velocity = Vector3.forward * -backSpeed;
        }

        if (CurrentAnimIsFinish())
        {
            isTransition = true;
        }

    }

    public override void Exit()
    {
        base.Exit();
    }
    public override void ChangeState()
    {
        base.ChangeState();

        controller.rigid.velocity = Vector3.zero;

        controller.rigid.isKinematic = true;
        StopMoveAgent();
        ChangeState(MonsterEnum.BaseState.Chase);
    }
}
