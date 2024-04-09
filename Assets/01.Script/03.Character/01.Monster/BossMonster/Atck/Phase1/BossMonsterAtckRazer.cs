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
    }

    public override void EnterAnimation()
        => ChangeAnimation("Attack 1");

    public override void Attack()
    {
        base.Attack();
        AtckCo = StartCoroutine(AtckRoutine());
        StartCoroutine(StopRoutine());
    }
    IEnumerator AtckRoutine()
    {
        while (true)
        {
            if (Physics.Raycast(
            controller.ownerState.transform.position + 
            ((controller.ownerState.transform.forward) * controller.ownerState.controller.transform.localScale.x), 
            controller.Target.position - Transform.position,
            out RaycastHit hit,
            distance))
            {
                IDamagable dam = hit.collider.GetComponent<IDamagable>();
                if (dam != null)
                {
                    //dam.TakeDamage()
                }
            }
            yield return new WaitForSeconds(repeatAtckTime);
        }
    }
    IEnumerator StopRoutine()
    {
        yield return new WaitForSeconds(stopTime);
        razer.gameObject.SetActive(false);
        StoptCoroutine(AtckCo);
        isTransition = true;
    }
    public override void Transition()
    {
        controller.EscapeState();
        StartCoroutine(routine);
    }

}
