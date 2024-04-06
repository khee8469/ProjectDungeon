using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSkillState : PlayerState
{
    public PlayerSkillState(PlayerController owner) : base(owner) { }

    public override void Enter()
    {
        if (controller.PlayerAttack.IsSkill_1Casting)
        {
            controller.Animator.Play("Skill_1");
        }
        else if (controller.PlayerAttack.IsSkill_2Casting)
        {
            controller.Animator.Play("Skill_2Casting");
        }

        controller.InputLimitEnter();
    }
    public override void Exit()
    {
        controller.InputLimitCancle();
    }
    public override void Transition()
    {
        if(!controller.PlayerAttack.IsSkill_1Casting && !controller.PlayerAttack.IsSkill_2Casting)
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
    }
    public override void Update()
    {
        Debug.Log("skill");
    }
    public override void LateUpdate()
    {

    }
    public override void FixedUpdate()
    {

    }
}