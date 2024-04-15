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
        if (controller.target == null)
        {
            isTransition = true;
            return;
        }
        controller.DebugLog("Chase");
        searchLoadCo = RestartCoroutine(searchLoadCo, SearchLoad());
        base.Enter();

        if (controller.agent.stoppingDistance != atckDistance)
            controller.agent.stoppingDistance = atckDistance;
    }

    public override void EnterAnimation() 
    {
        ChangeAnimation("Locomotion");
        controller.anim.SetFloat("Locomotion", 1);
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
            if(controller.IsDeath == false)
            {
                StartMoveAgent();
            }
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
