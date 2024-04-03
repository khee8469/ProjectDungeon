using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MonsterStun : MonsterState
{
    public override void Enter()
    {
        base.Enter();
        StopMoveAgent();
    }

    public override void EnterAnimation()
    {
        ChangeAnimation("Dodge");
    }
    public override void Update()
    {
        base.Update();
        if (CurrentAnimIsFinish())
            isTransition = true;
    }

    public override void ChangeState()
    {
        base.ChangeState();
        ChangeState(MonsterEnum.BaseState.Chase);
    }
}
