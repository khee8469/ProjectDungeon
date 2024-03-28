using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[SerializeField]
public class MonsterChase : MonsterState
{
    public override void Enter()
    {
        base.Enter();
        if (controller.target == null)
            isTransition = true;
        if(chaseCo != null)
            StopCoroutine(chaseCo);
        chaseCo = StartCoroutine(ChaseRoutine());
    }
    Coroutine chaseCo;
    IEnumerator ChaseRoutine()
    {
        while(true)
        {
            if(controller.target == null)
            {
                break;
            }
            else
            {

            }
            yield return new WaitForFixedUpdate();
        }
    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    public override void ChangeState()
    {
        if (controller.target == null)
            stateMachine.ChangeState(MonsterEnum.BaseState.Idle);
        else
            stateMachine.ChangeState(MonsterEnum.BaseState.Atck);
    }
    public override void Exit()
    {
        base.Exit();
    }
}
