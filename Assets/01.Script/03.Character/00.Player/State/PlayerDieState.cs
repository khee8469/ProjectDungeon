using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDieState : PlayerState
{

    public PlayerDieState(PlayerController owner) : base(owner) { }

    public override void Enter()
    {
        //마우스 이동, 공격 정지
        controller.InputLimitEnter();
        controller.Animator.Play("Die");
    }
    public override void Exit()
    {
        /*controller.PlayerCamera.enabled = true;
        controller.PlayerAttack.enabled = true;*/
    }
    public override void Transition()
    {
        //재시작시 Idle 상태로 전환?
    }
    public override void Update()
    {
        //Debug.Log("die");
    }
    public override void LateUpdate()
    {

    }
    public override void FixedUpdate()
    {

    }
}
