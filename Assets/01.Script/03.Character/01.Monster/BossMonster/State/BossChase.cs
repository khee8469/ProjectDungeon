using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossChase : MonsterState
{
    [SerializeField] float phaseOneDistance;
    [SerializeField] float phaseTwoDistance;
    [SerializeField] float earthQuakeDistance;
    [SerializeField] float swingDistance;
    MonsterEnum.BaseState changeState;
    BossMonsterController con;
    public override void Enter()
    {
        Debug.Log("Chaseing");
        if (controller.target == null)
        {
            isTransition = true;
            return;
        }
        if(con == null)
            con = controller as BossMonsterController;

        searchRoadCo = RestartCoroutine(searchRoadCo, SearchRoad());
        base.Enter();
        changeState = MonsterEnum.BaseState.END;
    }

    Coroutine searchRoadCo = null;
    IEnumerator SearchRoad()
    {
        while (true)
        {
            if (controller.IsDeath == false)
                StartMoveAgent();
            yield return new WaitForSeconds(0.2f);
        }
    }

    public override void EnterAnimation()
    {
        base.EnterAnimation();
        ChangeAnimation("Walk", 0.3f);
    }

    public override void Update()
    {
        base.Update();
        changeState = PhaseSkillCheck();
        if(con != null)
        {
            if (changeState == MonsterEnum.BaseState.END && con.earthQuakeReady)
                changeState = AtckCheck(earthQuakeDistance, MonsterEnum.BaseState.EarthQuake);
        }
        if (changeState == MonsterEnum.BaseState.END)
            changeState = AtckCheck(swingDistance, MonsterEnum.BaseState.Swing);

        if (changeState != MonsterEnum.BaseState.END)
            isTransition = true;
    }

    MonsterEnum.BaseState PhaseSkillCheck()
    {
        float distance = controller.Phase > 0 ? phaseTwoDistance : phaseOneDistance;
        if (con != null)
        {
            if (controller.Phase == 0)
            {
                if(con.razerReady)
                {
                    if (distance < Vector3.Distance(controller.transform.position, controller.target.position))
                    {
                        return MonsterEnum.BaseState.PhaseOne;
                    }
                }
            }
            else if(con.spinReady)
            {
                if (Vector3.Distance(controller.transform.position, controller.target.position) < distance)
                {
                    return MonsterEnum.BaseState.PhaseTwo;
                }
            }
        }
        return MonsterEnum.BaseState.END;
    }
    MonsterEnum.BaseState AtckCheck(float checkDistance, MonsterEnum.BaseState nextState)
    {
        if(controller.target == null)
            return MonsterEnum.BaseState.END;
        if (Vector3.Distance(controller.transform.position, controller.target.position) <= checkDistance)
            return nextState;
        else
            return MonsterEnum.BaseState.END;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void ChangeState()
    {
        base.ChangeState();
        StopCoroutine(searchRoadCo);
        if (controller.target == null)
            stateMachine.ChangeState(MonsterEnum.BaseState.Idle);
        else
            stateMachine.ChangeState(changeState);
    }

}