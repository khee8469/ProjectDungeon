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
        ChangeAnimation("Attack 2");
    }
    public override void Attack()
    {
        base.Attack();

    }
    public override void Transition() 
    {
        ChangeState(MonsterEnum.AttackState.RightSwing);
    }
    public override void Exit()
    {
        base.Exit();
    }

}
