using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSkillState : PlayerState
{
    public PlayerSkillState(PlayerController owner) : base(owner) { }

    public override void Enter()
    {
        controller.Animator.Play("Skill_1");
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
        //Debug.Log("skill");
    }
    public override void LateUpdate()
    {

    }
    public override void FixedUpdate()
    {

    }
}