using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackState : PlayerState
{
    public PlayerAttackState(PlayerController owner) : base(owner) { }

    public override void Enter()
    {
        //크리
        if (controller.PlayerAttack.CriticalCheck)
        {
            controller.Animator.Play("NormalAttackCri");
        }
        //노크리
        else
        {
            controller.Animator.Play("NormalAttack");
        }
        //controller.InputLimitEnter();
        //오디오 출력
        if (controller.CurCharacter == PlayerController.Character.Mirror)
        {
            controller.AudioManager.PlaySfx(AudioManager.Sfx.MirrorNormalAttack);
        }     
        else if(controller.CurCharacter == PlayerController.Character.Dimension)
        {
            controller.AudioManager.PlaySfx(AudioManager.Sfx.DimensionNormalAttack);
        }
            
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
        if (controller.CurHp <= 0)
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
