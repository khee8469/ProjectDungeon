using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerIdleState : PlayerState
{

    public PlayerIdleState(PlayerController owner) : base(owner) { }

    public override void Enter() 
    {
        
    }
    public override void Exit() 
    { 
    
    }
    public override void Transition()
    {
        if (controller.PlayerMove.MoveInput.x != 0 || controller.PlayerMove.MoveInput.z != 0)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Run);
        }
        if (controller.PlayerMove.IsRolling)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Rolling);
        }
        if (controller.PlayerAttack.IsAttacking)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Attack);
        }
        if (controller.Interacting)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Interacting);
        }
        if (controller.PlayerAttack.IsSkill_1Casting || controller.PlayerAttack.IsSkill_2Casting)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Skill);
        }

        //스킬
        //체인지
        if (controller.CurHp <= 0)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Die);
        }
    }
    public override void Update() 
    {
        //Debug.Log("idle");
        
    }
    public override void LateUpdate() 
    { 
    
    }
    public override void FixedUpdate() 
    { 
    
    }
}
