using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class BossMonsterAtckSpin : MonsterAtckState
{

    public override void Enter()
    {

        base.Enter();
        StartCoroutine(SpinRoutine());
    }

    IEnumerator SpinRoutine()
    {
        ChangeAnimation("Attack 5");
        while (true)
        {
            if (CurrentAnimIsFinish())
                break;
            yield return null;
        }
        int count = 0;
        //ChangeAnimation()
        while (true)
        {
            if(CurrentAnimIsFinish())
            {
                count++;
                if (count == 3)
                    break;
            }
            yield return null;
        }
        //ChangeAnimation()
        while(true)
        {
            if (CurrentAnimIsFinish())
                break;
            yield return null;
        }
        isTransition = true;
    }
    public override void Transition()
    {
        base.Transition();
        controller.EscapeState();
        StartCoroutine(routine);
    }
}
