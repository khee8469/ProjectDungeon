using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteractingState : PlayerState
{
    public PlayerInteractingState(PlayerController owner) : base(owner) { }

    public override void Enter()
    {
        
    }
    public override void Exit()
    {
        //애니메이션 종료
    }
    public override void Transition()
    {
        if (!controller.Interacting)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Idle);
        }
    }
    public override void Update()
    {
        Debug.Log("1234");
        //controller.PlayerMove.Jump();
    }
    public override void LateUpdate()
    {

    }
    public override void FixedUpdate()
    {

    }
}
