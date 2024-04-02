using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MonsterAtckNormal : MonsterAtckState
{
    public override void Enter()
    {
        base.Enter();
    }

    public override void EnterAnimation()
    {
        base.EnterAnimation();
        ChangeAnimation(animClipName);
    }
    public override void Update()
    {
        base.Update();
        if(controller.ownerState.controller.anim.GetCurrentAnimatorStateInfo(0).IsName(animClipName))
        {
            if (CurrentAnimIsFinish())
                controller.EscapeState();
        }

    }
    
}
