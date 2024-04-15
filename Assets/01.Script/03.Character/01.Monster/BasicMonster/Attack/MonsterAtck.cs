using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MonsterAtck : MonsterState
{
    public MonsterStateMachineAttack atckStateController;
    public MonsterAtckNormal monsterAtckNormal1;
    public MonsterAtckNormal monsterAtckNormal2;
    public MonsterAtckNormal monsterAtckNormal3;
    [SerializeField] AudioClip[] audioClips;
    public override void Enter()
    {
        base.Enter();
        StopMoveAgent("Locomotion");
        if (atckStateController == null)
        {
            atckStateController = new MonsterStateMachineAttack();
            atckStateController.SetBaseState(this);

            SetAddAtckState(MonsterEnum.AttackState.Howling, monsterAtckNormal3);
            monsterAtckNormal3.SetAnimationClipName("Attack_3");

            SetAddAtckState(MonsterEnum.AttackState.Swing, monsterAtckNormal1);
            monsterAtckNormal2.SetAnimationClipName("Attack_2");

            SetAddAtckState(MonsterEnum.AttackState.Rush, monsterAtckNormal2);
            monsterAtckNormal1.SetAnimationClipName("Attack_1");
        }
        SetChooseState();
    }
    void SetAddAtckState(MonsterEnum.AttackState type, MonsterAtckState state)
    {
        atckStateController.AddState(type, state);
        state.SetController(atckStateController);
        state.SetStateMachine(atckStateController);
    }
    void SetChooseState()
    {
        int ran = UnityEngine.Random.Range(0, 3);
        if (ran == 0)
            atckStateController.Start(MonsterEnum.AttackState.Swing);
        else if (ran == 1)
            atckStateController.Start(MonsterEnum.AttackState.Rush);
        else
            atckStateController.Start(MonsterEnum.AttackState.Howling);
        controller.audio?.PlayOneShot(audioClips[ran]);
    }
    public override void Update()
    {
        base.Update();
        if (isTransition)
            return;
        atckStateController.Update();
    }
    public override void ChangeState()
    {
        base.ChangeState();
        stateMachine.ChangeState(MonsterEnum.BaseState.Chase);
    }
    public override void Exit() 
    {
        base.Exit();
        atckStateController.ExitState();
    }
}
