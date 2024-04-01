using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MonsterAtck : MonsterState
{
    public MonsterStateMachineAttack atckStateController;
    public MonsterAtckNormal1 monsterAtckNormal1;
    public MonsterAtckNormal2 monsterAtckNormal2;
    public override void Enter()
    {
        base.Enter();
        StopMoveAgent();
        if (atckStateController == null)
        {
            atckStateController = new MonsterStateMachineAttack();
            atckStateController.SetBaseState(this);
            
            SetAddAtckState(MonsterEnum.AttackState.Swing, monsterAtckNormal1);
            SetAddAtckState(MonsterEnum.AttackState.Rush, monsterAtckNormal2);
        }
        SetChooseState();
    }
    void SetAddAtckState(MonsterEnum.AttackState type, MonsterAtckState state)
    {
        atckStateController.AddState(type, state);
        state.SetController(atckStateController);
        state.SetStateMachine(atckStateController);
    }
    void SetChooseState()
    {
        int ran = UnityEngine.Random.Range(0, 2);
        if (ran == 0)
            atckStateController.Start(MonsterEnum.AttackState.Swing);
        else
            atckStateController.Start(MonsterEnum.AttackState.Rush);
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
        stateMachine.ChangeState(MonsterEnum.BaseState.Chase);
    }
    public override void Exit() 
    {
        base.Exit();
        atckStateController.ExitState();
    }
}
