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
        else
        {
            StartMoveAgent();
            if (controller.agent.stoppingDistance != atckDistance)
                controller.agent.stoppingDistance = atckDistance;
        }
    }
    public override void EnterAnimation() 
    {
        ChangeAnimation("Locomotion");
        controller.anim.SetFloat("Locomotion", controller.moveSpeed);
    }
    public override void Update()
    {
        base.Update();
        if(controller.agent.remainingDistance >= controller.agent.stoppingDistance)
            return;
        else
        {
            float Distance = Vector3.Distance(controller.transform.position, controller.target.transform.position);
            if (Distance >= controller.agent.stoppingDistance)
            {
                StartMoveAgent();
            }
            else
                isTransition = true;
        }
            
    }

    public override void ChangeState()
    {
        if (controller.target == null)
            stateMachine.ChangeState(MonsterEnum.BaseState.Idle);
        else
            stateMachine.ChangeState(MonsterEnum.BaseState.Atck);
    }
}
