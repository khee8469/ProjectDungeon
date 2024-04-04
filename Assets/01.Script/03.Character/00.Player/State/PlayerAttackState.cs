using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackState : PlayerState
{
    public PlayerAttackState(PlayerController owner) : base(owner) { }

    public override void Enter()
    {
        //农府萍拿 魄窜
        int criInput = Random.Range(1, 101);

        //农府
        if (criInput < controller.critical)
        {
            controller.Animator.Play("NormalAttackCri");
        }
        //畴农府
        else
        {
            controller.Animator.Play("NormalAttack");
        }

    }
    public override void Exit()
    {

    }
    public override void Transition()
    {

        if (!controller.PlayerAttack.IsAttacking)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Idle);
        }
        if (controller.PlayerMove.IsRolling)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Rolling);
        }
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
