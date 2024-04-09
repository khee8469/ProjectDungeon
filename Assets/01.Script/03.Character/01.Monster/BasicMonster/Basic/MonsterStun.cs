using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MonsterStun : MonsterState
{
    public override void Enter()
    {
        StopMoveAgent("Locomotion");
        controller.DebugLog("Stun");
        base.Enter();
    }

    public override void EnterAnimation()
    {
        controller.anim.Play("Dodge", -1, 0);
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
