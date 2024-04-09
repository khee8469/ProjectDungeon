using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossMonsterAtckRightSwing : MonsterAtckState
{

    public override void Enter()
    {
        base.Enter();
    }

    public override void EnterAnimation()
    {

        ChangeAnimation("Attack 3");
    }
    bool  CheckTargetPos()
    {

        return true;
    }

    public override void Transition()
    {
        if (CheckTargetPos())
        {
            return;
        }
        controller.EscapeState();
    }
    public override void Exit()
    {
        base.Exit();
    }
}
