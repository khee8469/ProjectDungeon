using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class PlayerRollingState : PlayerState
{

    public PlayerRollingState(PlayerController owner) : base(owner) { }

    public override void Enter()
    {
        controller.Animator.Play("Dash");
        //구르기중 데미지 안맞게
    }
    public override void Exit()
    {
        //구르기 애니메이션 종료
        //데미지 맞게
    }
    public override void Transition()
    {
        if (!controller.PlayerMove.isRolling)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Idle);
        }
    }
    public override void Update()
    {
        Debug.Log("rolling");
        controller.PlayerMove.Controller.Move(controller.PlayerMove.InputDirection * controller.PlayerMove.DashPower * Time.deltaTime);
    }
    public override void LateUpdate()
    {

    }
    public override void FixedUpdate()
    {

    }
}
