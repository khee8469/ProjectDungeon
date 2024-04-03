using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MonsterHit : MonsterState
{
    public override void Enter()
    {
        base.Enter();
        StopMoveAgent();
    }
    public override void EnterAnimation()
    {
        ChangeAnimation("Get_hit");
    }
    public override void Update()
    {
        if (CurrentAnimIsFinish())
            isTransition = true;
    }
    public override void ChangeState()
    {
        base.ChangeState();
        ChangeState(MonsterEnum.BaseState.Chase);
    }
    public override void Exit()
    {
        base.Exit();
    }
}
