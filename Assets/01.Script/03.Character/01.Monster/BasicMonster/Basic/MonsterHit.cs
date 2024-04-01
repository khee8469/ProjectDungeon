using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MonsterHit : MonsterState
{
    public override void Enter()
    {
        base.Enter();
        StopMoveAgent();
    }
    public override void EnterAnimation()
    {
        controller.anim.SetTrigger("GotHit");
    }
    public override void Update()
    {
        if (CurrentAnimIsFinish())
            isTransition = true;
    }
    public override void Exit()
    {
        base.Exit();
    }
}
