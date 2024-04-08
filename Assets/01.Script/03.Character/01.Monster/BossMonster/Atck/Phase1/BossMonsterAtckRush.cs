using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class BossMonsterAtckRush : MonsterAtckState
{
    [SerializeField] float rushSpeed;
    [SerializeField] float stopTime;
    Coroutine MoveCo = null;
    public override void Enter()
    {
        base.Enter();
        MoveCo = StartCoroutine(StopSpeed());
    }

    public override void EnterAnimation()
        => ChangeAnimation("Attack 1");

    IEnumerator StopSpeed()
    {
        while (true)
        {
            if (controller.ownerState.GetAnimNormalTime > stopTime)
            {
                Rigidbody.velocity = Vector3.zero;
                yield break; 
                Rigidbody.velocity = Transform.forward * rushSpeed;
            }
        }
    }

    public override void Transition()
        => controller.ExitState();

    public override void Exit()
        => StoptCoroutine(MoveCo);
}
