using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MonsterAtck : MonsterState
{
    public MonsterStateMachineAttack atckStateController;

    void SetAtckState()
    {

    }
    void SetCurrentAtckState()
    {

    }
    public override void Enter()
    {
        base.Enter();
        if (atckStateController == null)
        {
            atckStateController = new MonsterStateMachineAttack();
            atckStateController.SetBaseState(this);
            SetAtckState();
        }
        SetCurrentAtckState();
    }
    public override void Update()
    {
        base.Update();
        if (isTransition)
            return;
        atckStateController.Update();
    }
    public override void ChangeState()
    {
        base.ChangeState();
        stateMachine.ChangeState(MonsterEnum.BaseState.Idle);
    }
    public override void Exit() 
    {
        base.Exit();
        atckStateController.ExitState();
    }
}
