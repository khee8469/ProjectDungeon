using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;
[Serializable]
public class MonsterAtckNormal2 : MonsterAtckState
{
    public override void Enter()
    {
        base.Enter();
    }

    public override void EnterAnimation()
    {
        base.EnterAnimation();
        ChangeAnimation("Attack_2");
    }
    public override void Update()
    {
        base.Update();
        if (CurrentAnimIsFinish())
            controller.EscapeState();
    }
}
