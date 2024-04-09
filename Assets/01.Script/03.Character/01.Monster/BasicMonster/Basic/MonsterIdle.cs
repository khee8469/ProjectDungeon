using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MonsterIdle : MonsterState
{
    public override void Enter()
    {
        base.Enter();
        StopMoveAgent("Locomotion");
        controller.DebugLog("Idle");
    }
    public override void EnterAnimation()
    {
        ChangeAnimation("Locomotion", .3f);
    }
    public override void Update()
    {
        base.Update();
    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    public override void ChangeState()
    {
       
    }
    public override void Exit()
    {
        base.Exit();
    }
}
