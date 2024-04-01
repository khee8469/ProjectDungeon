using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MonsterDead : MonsterState
{
    public override void Enter()
    {
        base.Enter();
        controller.anim.SetTrigger("Death");
        controller.IsDeath = true;
    }
    public override void ChangeState()
    {
        base.ChangeState();
    }
}
