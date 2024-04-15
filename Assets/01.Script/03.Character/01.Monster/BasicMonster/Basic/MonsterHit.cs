using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MonsterHit : MonsterState
{
    [SerializeField] AudioClip[] clips;
    public override void Enter()
    {
        base.Enter();
        StopMoveAgent("Locomotion");
        controller.DebugLog("Hit");
    }
    public override void EnterAnimation()
    {
        controller.anim.Play("Get_hit", -1, 0);
    }
    public override void StartClip()
    {
        base.StartClip();
        ClipOneShot(clips[UnityEngine.Random.Range(0, clips.Length)]);
    }
    public override void Update()
    {
        if (CurrentAnimIsFinish())
            isTransition = true;
    }
    public override void ChangeState()
    {
        base.ChangeState();
        ChangeState(MonsterEnum.BaseState.Chase);
    }
    public override void Exit()
    {
        base.Exit();
    }
}
