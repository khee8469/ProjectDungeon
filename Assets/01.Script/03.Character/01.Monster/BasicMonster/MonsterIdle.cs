using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MonsterIdle : MonsterState
{
    [SerializeField] Vector2 idleRandomTime;
    float idleTime;
    public override void Enter()
    {
        base.Enter();
       
        idleTime = RandomTime(idleRandomTime);
        if (IdleCo != null)
            StopCoroutine(IdleCo);
        StartCoroutine(IdleRoutine());

    }
    public override void EnterAnimation()
    {
        controller.anim.CrossFade("Locomotion", .3f);
        controller.anim.SetFloat("Locomotion", 0);
        Debug.Log("Idle");

    }
    public override void Update()
    {
        base.Update();
        if (controller.target != null)
        {
            isTransition = true;

            if (IdleCo != null)
                StopCoroutine(IdleCo);
        }
    }
    Coroutine IdleCo;
    IEnumerator IdleRoutine()
    {
        yield return new WaitForSeconds(idleTime);
        isTransition = true;
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    public override void ChangeState()
    {
        if(controller.target != null)
        {
            stateMachine.ChangeState(MonsterEnum.BaseState.Chase);
        }
        else
        {
            stateMachine.ChangeState(MonsterEnum.BaseState.Around);
        }
       
    }
    public override void Exit()
    {
        base.Exit();
        if (IdleCo != null)
            StopCoroutine(IdleCo);
    }
}
