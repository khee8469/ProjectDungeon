using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossMonsterAtckRightSwing : MonsterAtckState
{
    public override void EnterAnimation()
    {

        ChangeAnimation("Attack 3");
    }
    bool  CheckTargetPos()
    {
        Vector3 dir = controller.ownerState.controller.transform.position - controller.Target.position;
        return true;
    }

    public override void Transition()
    {
        if(CheckTargetPos())
        {
            //ChangeState();
            return;
        }
        controller.ExitState();
    }
    public override void Exit()
    {

    }


}
