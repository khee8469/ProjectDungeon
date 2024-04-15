using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossHit : MonsterState
{
    [SerializeField] AudioClip clips;
    [Range(5, 1)]
    [SerializeField] float backSpeed;
    [Range(1, 0)]
    [SerializeField] float startTime;
    [Range(1,0.5f)]
    [SerializeField] float stopTIme;
    public override void Enter()
    {
        base.Enter();
        controller.rigid.isKinematic = false;
        controller.rigid.velocity = Vector3.zero;
        StopMoveAgent();
        moveCo = RestartCoroutine(moveCo, MoveRoutine());
    }
    public override void EnterAnimation()
    {
        base.EnterAnimation();
        ChangeAnimation("Got Hit", 0);
    }
    Coroutine moveCo = null;
    public override void StartClip()
    {
        base.StartClip();
        if(clips != null)
            ClipOneShot(clips);
    }
    IEnumerator MoveRoutine()
    {
        while(true)
        {
            if (controller.anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= startTime)
            {
                controller.rigid.velocity = Vector3.forward * -backSpeed;
                break;
            }
            yield return null;
        }
        while(true)
        {
            if(controller.anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= stopTIme)
            {
                controller.rigid.velocity = Vector3.zero;
                break;
            }
            yield return null;
        }
    }
    public override void Update()
    {
        base.Update();
       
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
        StopCoroutine(moveCo);
        controller.rigid.velocity = Vector3.zero;
        ChangeState(MonsterEnum.BaseState.BackWalk);
    }
}
