using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using static Unity.VisualScripting.AnnotationUtility;

[SerializeField]
public class MonsterAround : MonsterState
{
    [SerializeField] Vector2 randomWalkTime;
    float checkDistance;
    float walkTime;
    bool isRot;
    public override void Enter()
    {
        base.Enter();
        if (controller.target == null)
            isTransition = true;
        walkTime = RandomTime(randomWalkTime);
        if (walkTimeCo != null)
            StopCoroutine(walkTimeCo);
        walkTimeCo = StartCoroutine(WalkTimeRoutine());
        if (walkCo != null)
            StopCoroutine(walkCo);
        walkCo = StartCoroutine(WalkRoutine());
    }

    Coroutine turnCo;
    IEnumerator TrunRoutine()
    {
        Quaternion aRotation = controller.transform.rotation;
        Quaternion bRotation = Quaternion.LookRotation(Vector3.right);
        while (true)
        {
            if (controller.transform.rotation == bRotation)
                break;
            controller.transform.rotation = Quaternion.Lerp(aRotation, bRotation, 0.5f);
            yield return new WaitForFixedUpdate();
        }
        isRot = false;
    }
    Coroutine walkCo;
    IEnumerator WalkRoutine()
    {
        while(true)
        {
            if (isRot == false)
            {
                Vector3 dir = Direction();
                if (dir.sqrMagnitude == 0)
                {
                    isRot = true;
                    if (turnCo != null)
                        StopCoroutine(turnCo);
                    turnCo = StartCoroutine(TrunRoutine());
                }
                else
                {
                    if (controller.target != null)
                        isTransition = true;
                }
                controller.rigid.velocity = dir * controller.moveSpeed;
            }
            yield return new WaitForFixedUpdate();
        }
    }
    Coroutine walkTimeCo;
    IEnumerator WalkTimeRoutine()
    {
        yield return walkTime;
        isTransition = true;
    }
    Vector3 Direction()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.forward, out hit, checkDistance))
        {
            return Vector3.forward;
        }
        return Vector3.zero;
    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    public override void ChangeState()
    {
        if (controller.target == null)
            stateMachine.ChangeState(MonsterEnum.BaseState.Idle);
        else
            stateMachine.ChangeState(MonsterEnum.BaseState.Chase);
    }
    public override void Exit()
    {
        base.Exit();
        if (walkTimeCo != null)
            StopCoroutine(walkTimeCo);
    }
}
