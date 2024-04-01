using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class MonsterChase : MonsterState
{
    [SerializeField] float atckDistance;
    public override void Enter()
    {
        base.Enter();
        if (controller.target == null)
            isTransition = true;
        if(chaseCo != null)
            StopCoroutine(chaseCo);
        chaseCo = StartCoroutine(ChaseRoutine());
    }
    public override void EnterAnimation() 
    {
        controller.anim.SetTrigger("IsIdle");
        controller.anim.SetFloat("Locomotion", controller.moveSpeed);
    }
    Coroutine chaseCo;
    IEnumerator ChaseRoutine()
    {
        while(true)
        {
            if(controller.target == null)
            {
                isTransition = true;
                break;
            }
            else
            {
                if(Vector3.Distance(controller.target.transform.position,controller.transform.position) >= atckDistance)
                {
                    controller.transform.LookAt(controller.target.transform);
                    Vector3 dir = (controller.target.transform.position - controller.transform.position).normalized;
                    Vector3 move = dir * controller.moveSpeed;
                    Debug.Log("몬스터 이동");
                }
                else
                {
                    isTransition = true;
                }
            }
            yield return new WaitForFixedUpdate();
        }
    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    public override void ChangeState()
    {
        if (controller.target == null)
            stateMachine.ChangeState(MonsterEnum.BaseState.Idle);
        else
            stateMachine.ChangeState(MonsterEnum.BaseState.Atck);
    }
    public override void Exit()
    {
        base.Exit();
    }
}
