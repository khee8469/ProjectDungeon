using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossMonsterAtckLeftSwing : MonsterAtckState
{
    public override void Enter()
    {
        base.Enter();
    }
    public override void EnterAnimation() 
    {
        animClipName = "Attack 2";
        ChangeAnimation(animClipName);
    }
    public override void Attack()
    {
        base.Attack();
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
        ChangeState(MonsterEnum.AttackState.RightSwing);
    }
    public override void Exit()
    {
        base.Exit();
    }

}
