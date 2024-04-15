using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class PlayerRollingState : PlayerState
{

    public PlayerRollingState(PlayerController owner) : base(owner) { }

    //어디로 굴럿는지 확인후 원상복구용
    bool left;
    bool right;

    public override void Enter()
    {
        //아무것도 안누르고 구르면 앞구르기
        if (controller.PlayerMove.InputZ == 0 && controller.PlayerMove.InputX == 0)
        {
            controller.Animator.SetFloat("Direction", 1);
        }
        //좌우만 누르고 구르면
        else if(controller.PlayerMove.InputZ == 0 && controller.PlayerMove.InputX != 0)
        {
            if(controller.PlayerMove.InputX > 0)
            {
                controller.BaseRolling.Rotate(0, 90, 0);
                right = true;
            }
            else
            {
                controller.BaseRolling.Rotate(0, -90, 0);
                left = true;
            }
            controller.Animator.SetFloat("Direction", 1);
        }
        else
        {
            if(controller.PlayerMove.InputZ > 0)
            {
                controller.Animator.SetFloat("Direction", 1);
            }
            else
            {
                controller.Animator.SetFloat("Direction", -1);
            } 
        }
        controller.Animator.SetBool("Rolling", true);


        //오디오 출력
        controller.AudioManager.PlaySfx(AudioManager.Sfx.MirrorDash);


        //무적판정
        controller.gameObject.layer = 0;
        //controller.InputLimitEnter();
    }
    public override void Exit()
    {
        if (right)
        {
            controller.BaseRolling.Rotate(0, -90, 0);
            right = false;
        }
        else if (left)
        {
            controller.BaseRolling.Rotate(0, 90, 0);
            left = false;
        }
        controller.Animator.SetBool("Rolling", false);
        //무적해체
        controller.gameObject.layer = LayerMask.NameToLayer("Player");
        //controller.InputLimitCancle();
    }
    public override void Transition()
    {
        if (!controller.PlayerMove.IsRolling)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Idle);
        }
        if (controller.CurHp <= 0)
        {
            stateMachine.ChangeState(PlayerController.MoveState.Die);
        }
    }
    public override void Update()
    {
        controller.PlayerMove.Rolling();
        //Debug.Log("rolling");
    }
    public override void LateUpdate()
    {

    }
    public override void FixedUpdate()
    {

    }
}
