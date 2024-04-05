using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossChase : MonsterState
{
    [SerializeField] float atckDistance;
    public override void Enter()
    {
        if (controller.target == null)
        {
            isTransition = true;
            return;
        }
        searchLoadCo = RestartCoroutine(searchLoadCo, SearchLoad());
        base.Enter();

        if (controller.agent.stoppingDistance != atckDistance)
            controller.agent.stoppingDistance = atckDistance;
    }
    Coroutine searchLoadCo = null;
    IEnumerator SearchLoad()
    {
        while (true)
        {
            if (controller.IsDeath == false)
            {
                StartMoveAgent();
            }
            yield return new WaitForSeconds(0.2f);
        }
    }
    public override void EnterAnimation()
    {
        base.EnterAnimation();
        ChangeAnimation("Walk");
    }
    public override void Update()
    {
        base.Update();
        if (controller.agent.remainingDistance > controller.agent.stoppingDistance)
            return;
        else
        {
            isTransition = true;
        }
    }
    public override void Exit()
    {
        base.Exit();
    }
    public override void ChangeState()
    {
        base.ChangeState();
        StopCoroutine(searchLoadCo);
        if (controller.target == null)
            stateMachine.ChangeState(MonsterEnum.BaseState.Idle);
        else
            stateMachine.ChangeState(MonsterEnum.BaseState.Atck);
    }
}