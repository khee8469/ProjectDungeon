using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossAtck : MonsterState
{
    BossPhaseOne one;
    BossPhaseTwo two;

    public override void Enter()
    {
        base.Enter();
    }   
    public override void EnterAnimation()
    {
        base.EnterAnimation();
    }
    public override void Update()
    {
        base.Update();
        isTransition = true;
    }
    public override void Exit()
    {
        base.Exit();
    }
    public override void ChangeState()
    {
        base.ChangeState();

        if (controller.Phase == 1)
            controller.fsm.ChangeState(MonsterEnum.BaseState.PhaseOne);
        else
            controller.fsm.ChangeState(MonsterEnum.BaseState.PhaseTwo);
    }
}
