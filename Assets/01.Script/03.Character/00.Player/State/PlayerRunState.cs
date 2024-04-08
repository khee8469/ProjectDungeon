using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRunState : PlayerState
{
    public PlayerRunState(PlayerController owner) : base(owner) { }

    public override void Enter()
    {
        /*controller.Animator.SetFloat("Zspeed", controller.PlayerMove.MoveInput.z);
        controller.Animator.SetFloat("Xspeed", controller.PlayerMove.MoveInput.x);*/

        controller.Animator.SetBool("Move", true);
    }
    public override void Exit()
    {
        controller.Animator.SetBool("Move", false);
    }
    public override void Transition()
    {

        if (controller.PlayerMove.MoveInput.x == 0 && controller.PlayerMove.MoveInput.z == 0)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Idle);
        }
        if (controller.PlayerMove.IsRolling)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Rolling);
        }
        if (controller.Interacting)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Interacting);
        }
        if (controller.PlayerAttack.IsAttacking)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Attack);
        }
        if (controller.PlayerAttack.IsSkill_1Casting || controller.PlayerAttack.IsSkill_2Casting)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Skill);
        }

        //스킬
        //체인지

        if (controller.hp <= 0)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Die);
        }
    }
    public override void Update()
    {
        //MOVE블렌딩 전환용
        controller.Animator.SetFloat("Zspeed", controller.PlayerMove.MoveInput.z);
        controller.Animator.SetFloat("Xspeed", controller.PlayerMove.MoveInput.x);

        //Debug.Log("run");
        controller.PlayerMove.Move();
    }
    public override void LateUpdate()
    {

    }
    public override void FixedUpdate()
    {
        
    }
}
