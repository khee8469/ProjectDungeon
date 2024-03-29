using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterStateMachineBase : BaseStateMachine<MonsterEnum.BaseState>
{
    public override void ChangeState(MonsterEnum.BaseState stateEnum)
    {
        base.ChangeState(stateEnum);
        curState.Exit();
        curState = stateDic[stateEnum];
        curState.Enter();
    }
}
public class MonsterStateMachineAttack : BaseStateMachine<MonsterEnum.AttackState>
{
    private MonsterState ownerState;
    public void SetBaseState(MonsterState state) => ownerState = state;
    public void EscapeState() => ownerState.isTransition = true;
    public void ExitState() => curState.Exit();
}
