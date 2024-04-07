using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossIdle : MonsterState
{
    public override void Enter()
    {
        base.Enter();
    }
    public override void EnterAnimation()
    {
        base.EnterAnimation();
        ChangeAnimation("Idle");
    }
    public override void Update()
    {
        base.Update();
        if(controller.target != null)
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
        if (controller.target != null)
            ChangeState(MonsterEnum.BaseState.Chase);
    }
}