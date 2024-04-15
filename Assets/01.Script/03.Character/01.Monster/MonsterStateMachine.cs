using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterStateMachineBase : BaseStateMachine<MonsterEnum.BaseState>
{
    public override void ChangeState(MonsterEnum.BaseState stateEnum)
    {
        base.ChangeState(stateEnum);
    }
    public void Attack()
    {
        MonsterState state = curState as MonsterState;
        state?.Attack();
    }
    public void StartAudio()
    {
        MonsterState state = curState as MonsterState;
        state?.StartClip();
    }
}
public class MonsterStateMachineAttack : BaseStateMachine<MonsterEnum.AttackState>
{
    public Transform Target 
    {
        get 
        { 
            return ownerState.controller.target.target; 
        }
    }
    public MonsterState ownerState { get; protected set; }
    public void SetBaseState(MonsterState state) => ownerState = state;
    public void EscapeState() => ownerState.isTransition = true;
    public void ExitState() => curState.Exit();
    public void Attack()
    {
        MonsterAtckState state = curState as MonsterAtckState;
        state?.Attack();
    }
    public void StartAudio()
    {
        MonsterAtckState state = curState as MonsterAtckState;
        state?.StartClip();
    }
}
