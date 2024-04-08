using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossMonsterAtckLeftSwing : MonsterAtckState
{
    public override void Enter()
    {
        base.Enter();
    }
    public override void EnterAnimation() 
    {
        ChangeAnimation("Attack 2");
    }

    bool CheckTargetPos()
    {
        Vector3 dir = controller.ownerState.controller.transform.position - controller.Target.position;
        return true;
    }

    public override void Transition() 
    { 
        if(CheckTargetPos())
        {
            ChangeState(MonsterEnum.AttackState.Rush);
            return;
        }
        controller.ExitState();
    }
    public override void Exit()
    {
        base.Exit();
    }

}
