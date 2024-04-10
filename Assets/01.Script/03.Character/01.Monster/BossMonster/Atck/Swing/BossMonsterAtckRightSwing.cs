using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossMonsterAtckRightSwing : MonsterAtckState
{

    public override void Enter()
    {
        base.Enter();
        Vector3 dir = controller.ownerState.transform.ForwardToTargetDirection(controller.Target);

        if (dir.z < 2.5)
        {
            animClipName = "Attack 3";
            ChangeAnimation(animClipName);
        }
        else
        {
            isTransition = true;
        }
    }

    public override void Update()
    {
        base.Update();
        if (controller.ownerState.controller.anim.GetCurrentAnimatorStateInfo(0).IsName(animClipName))
            if (CurrentAnimIsFinish())
                isTransition = true;
    }
    public override void Transition()
    {
        if(isTransition)
            controller.EscapeState();
    }
    public override void Exit()
    {
        base.Exit();
    }
}
