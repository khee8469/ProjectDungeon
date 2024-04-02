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
        {
            isTransition = true;
            return;
        }
        searchLoadCo = RestartCoroutine(searchLoadCo, SearchLoad());
        
        if (controller.agent.stoppingDistance != atckDistance)
            controller.agent.stoppingDistance = atckDistance;
    }
    public override void EnterAnimation() 
    {
        ChangeAnimation("Locomotion");
        controller.anim.SetFloat("Locomotion", controller.moveSpeed);
    }
    public override void Update()
    {
        base.Update();
        if(controller.agent.remainingDistance > controller.agent.stoppingDistance)
            return;
        else
        {
            isTransition = true;   
        }
            
    }
    Coroutine searchLoadCo = null;
    IEnumerator SearchLoad()
    {
        while(true)
        {
            StartMoveAgent();
            yield return new WaitForSeconds(0.2f);
        }
    }
    public override void ChangeState()
    {
        StopCoroutine(searchLoadCo);
        if (controller.target == null)
            stateMachine.ChangeState(MonsterEnum.BaseState.Idle);
        else
            stateMachine.ChangeState(MonsterEnum.BaseState.Atck);
    }
}
