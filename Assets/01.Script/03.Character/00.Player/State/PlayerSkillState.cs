using UnityEngine;

public class PlayerSkillState : PlayerState
{
    public PlayerSkillState(PlayerController owner) : base(owner) { }

    public override void Enter()
    {
        if (controller.PlayerAttack.IsSkill_1Casting)
        {
            controller.Animator.Play("Skill_1");
            //오디오 출력

            if (controller.CurCharacter == PlayerController.Character.Mirror)
            {
                controller.AudioManager.PlaySfx(AudioManager.Sfx.MirrorSkill_1Creating);
            }
            else if (controller.CurCharacter == PlayerController.Character.Dimension)
            {
                controller.AudioManager.PlaySfx(AudioManager.Sfx.DimensionSkill_1Creating);
            }
            
        }
        else if (controller.PlayerAttack.IsSkill_2Casting)
        {
            controller.Animator.Play("Skill_2Casting");
            //오디오 출력
            if (controller.CurCharacter == PlayerController.Character.Mirror)
            {
                controller.AudioManager.PlaySfx(AudioManager.Sfx.MirrorSkill_2);
            }
            else if (controller.CurCharacter == PlayerController.Character.Dimension)
            {
                controller.AudioManager.PlaySfx(AudioManager.Sfx.MirrorSkill_2);
            }
            
        }
        //controller.InputLimitEnter();
    }
    public override void Exit()
    {
        //controller.InputLimitCancle();
    }
    public override void Transition()
    {
        if (!controller.PlayerAttack.IsSkill_1Casting && !controller.PlayerAttack.IsSkill_2Casting)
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
        //Debug.Log("skill");
    }
    public override void LateUpdate()
    {

    }
    public override void FixedUpdate()
    {

    }
}