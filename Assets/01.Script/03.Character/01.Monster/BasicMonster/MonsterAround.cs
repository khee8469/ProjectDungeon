using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class MonsterAround : MonsterState
{
    [SerializeField] Vector2 randomWalkTime;
    [SerializeField] float checkDistance;
    float walkTime;
    bool isRot;
    public override void Enter()
    {
        base.Enter();
        if (controller.target != null)
            isTransition = true;
        walkTime = RandomTime(randomWalkTime);
        walkTimeCo = RestartCoroutine(walkTimeCo, WalkTimeRoutine());
        walkCo = RestartCoroutine(walkCo, WalkRoutine());
    }

    public override void EnterAnimation()
    {
        controller.anim.CrossFade("Locomotion", .3f);
        controller.anim.SetFloat("Locomotion", controller.moveSpeed);
    }

    Coroutine turnCo;
    IEnumerator TrunRoutine()
    {
        controller.rigid.velocity = Vector3.zero;
        Quaternion aRotation = controller.transform.rotation;
        Quaternion bRotation = Quaternion.LookRotation(controller.transform.right);
        controller.rigid.constraints = RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezeRotationX;

        float time = 0;
        while (time <= 1)
        {
            if (controller.transform.rotation == bRotation)
                break;
            controller.transform.rotation = Quaternion.Lerp(aRotation, bRotation, time);
            time += Time.deltaTime * 2;
            yield return null;
        }
        controller.rigid.constraints |= RigidbodyConstraints.FreezeRotationY;
        isRot = false;
    }
    Coroutine walkCo;
    IEnumerator WalkRoutine()
    {
        isRot = false;
        while (true)
        {
            if (isRot == false)
            {
                Vector3 dir = Direction();
                if (dir.sqrMagnitude == 0)
                {
                    isRot = true;
                    turnCo = RestartCoroutine(turnCo, TrunRoutine());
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
        yield return new WaitForSeconds(walkTime);
        isTransition = true;
    }
    Vector3 Direction()
    {
        Vector3 currentPos = transform.position + (Vector3.up * 0.5f);
        if (Physics.Raycast(currentPos, transform.forward, out RaycastHit hit, checkDistance))
            return Vector3.zero;
        return transform.forward;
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
        StopCoroutine(walkTimeCo);
        //StopCoroutine(turnCo);
        StopCoroutine(walkCo);
    }
}
