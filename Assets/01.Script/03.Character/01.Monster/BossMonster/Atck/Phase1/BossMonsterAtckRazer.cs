using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class BossMonsterAtckRazer : MonsterAtckState
{
    [SerializeField] float repeatAtckTime;
    [SerializeField] float stopTime;
    [SerializeField] float distance;
    Coroutine AtckCo = null;
    [SerializeField] ParticleSystem razer;
    public override void Enter()
    {
        base.Enter();
        AtckCo = StartCoroutine(AtckRoutine());
        StartCoroutine(StopRoutine());
    }

    public override void EnterAnimation()
        => ChangeAnimation("Attack 1");

    IEnumerator AtckRoutine()
    {
        while (true)
        {
            if(Vector3.Distance(controller.Target.position,controller.ownerState.transform.position) < distance)
            {

            }
            yield return new WaitForSeconds(repeatAtckTime);
        }
    }
    IEnumerator StopRoutine()
    {
        yield return new WaitForSeconds(stopTime);
        StoptCoroutine(AtckCo);
        isTransition = true;
    }
    public override void Transition()
        => controller.EscapeState();

}
