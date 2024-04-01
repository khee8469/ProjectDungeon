using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MonsterAtckNormal1 : MonsterAtckState
{
    public override void Enter()
    {
        base.Enter();
    }

    public override void EnterAnimation()
    {
        base.EnterAnimation();
        ChangeAnimation("Attack_1");
    }
    public override void Update()
    {
        base.Update();
        if (CurrentAnimIsFinish())
            controller.EscapeState();
    }
    
}
