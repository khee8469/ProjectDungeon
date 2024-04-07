using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackState : PlayerState
{
    public PlayerAttackState(PlayerController owner) : base(owner) { }

    public override void Enter()
    {
        //农府
        if (controller.PlayerAttack.CriticalCheck)
        {
            controller.Animator.Play("NormalAttackCri");
        }
        //畴农府
        else
        {
            controller.Animator.Play("NormalAttack");
        }
        //controller.InputLimitEnter();
    }
    public override void Exit()
    {
        //controller.InputLimitCancle();
    }
    public override void Transition()
    {

        if (!controller.PlayerAttack.IsAttacking)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Idle);
        }
        /*if (controller.PlayerMove.IsRolling)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Rolling);
        }*/
        if (controller.hp <= 0)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Die);
        }
    }
    public override void Update()
    {
        //Debug.Log("attack");

    }
    public override void LateUpdate()
    {

    }
    public override void FixedUpdate()
    {

    }
}
