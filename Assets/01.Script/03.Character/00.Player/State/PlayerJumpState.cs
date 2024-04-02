using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJumpState : PlayerState
{
    public PlayerJumpState(PlayerController owner) : base(owner) { }

    public override void Enter()
    {
        //controller.Animator.Play("Jump");
    }
    public override void Exit()
    {
        //애니메이션 종료
    }
    public override void Transition()
    {
        if (!controller.PlayerMove.IsJumping)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Idle);
        }
    }
    public override void Update()
    {
        Debug.Log("jump");
        //controller.PlayerMove.Jump();
    }
    public override void LateUpdate()
    {

    }
    public override void FixedUpdate()
    {

    }
}
