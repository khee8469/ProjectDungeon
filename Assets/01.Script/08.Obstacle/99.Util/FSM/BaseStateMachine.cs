using System;
using System.Collections.Generic;
using System.Diagnostics;

public class BaseStateMachine<T> where T : Enum
{
    protected Dictionary<T, BaseState<T>> stateDic = new Dictionary<T, BaseState<T>>();
    protected BaseState<T> curState;

    public void Start(T startState)
    {
        curState = stateDic[startState];
        curState.Enter();
    }

    public void Update()
    {
        curState.Update();
        curState.Transition();
    }

    public void LateUpdate()
    {
        curState.LateUpdate();
    }

    public void FixedUpdate()
    {
        curState.FixedUpdate();
    }

    public void AddState(T stateEnum, BaseState<T> state)
    {
        state.SetStateMachine(this);
        stateDic.Add(stateEnum, state);
    }

    public virtual void ChangeState(T stateEnum)
    {
        curState.Exit();
        curState = stateDic[stateEnum];
        curState.Enter();
    }
}
