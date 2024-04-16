using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.UI;

public static class TargetExtension
{
    public static Vector3 ForwardToTargetDirection(this Transform owner, Transform target)
    {
        //Vector3 toTargetVector = target.position - owner.position;
        //Vector3 relativeVector = Quaternion.Euler(0, -owner.eulerAngles.y, 0) * toTargetVector;
        //return owner.forward * relativeVector.magnitude;
        Vector3 toTargetVector = target.position - owner.position;
        Vector3 relativeVector = owner.InverseTransformDirection(toTargetVector);
        return relativeVector.normalized * toTargetVector.magnitude;
    }
}
public class MonsterState : BaseState<MonsterEnum.BaseState>
{
    public MonsterController controller { get; protected set; }
    [HideInInspector] public string animClipName;
    //public string SetValueName = null;
    public Transform transform 
    { 
        get { return controller.transform; } 
    }
    [HideInInspector] public bool isTransition = false;
    public void SetController(MonsterController _controller)
        => controller = _controller;
    public override void Enter()
    {
        isTransition = false;
        EnterAnimation();
    }
    public virtual void EnterAnimation() { }
    public override void Exit() {   }
    public override void Transition()
    {
        if(isTransition)
            ChangeState();
    }
    public virtual void ChangeState()   { }
    public void ChangeAnimation(string animName, float transitionNormal = 0.2f)
        => controller.anim.CrossFade(animName, transitionNormal);

    protected bool CurrentAnimIsFinish(float value = 1)
        => controller.anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= value;
    protected Coroutine StartCoroutine(IEnumerator routine)
        => controller?.StartCoroutine(routine);
    protected void StopCoroutine(Coroutine coroutine)
    {
        if(coroutine != null)
            controller.StopCoroutine(coroutine);
    }
    protected Coroutine RestartCoroutine(Coroutine coroutine, IEnumerator routine)
    {
        StopCoroutine(coroutine);
        return StartCoroutine(routine);
    }
    protected void StartMoveAgent()
    {
        if(controller != null)
        {
            if (controller.target != null)
            {
                if (controller.agent.isStopped)
                    controller.agent.isStopped = false;
                if (controller.agent.speed == 0)
                    controller.agent.speed = controller.moveSpeed;
                Debug.Log(controller.target.target.position);
                controller.agent.SetDestination(controller.target.target.position);

            }
            else
            {
                Debug.Log("target Missing");
            }
        }
        else
        {
            Debug.Log("controller Missing");
        }
        
    }
    protected void StopMoveAgent(string valueName = null)
    {
        if (controller != null)
        {
            controller.agent.SetDestination(controller.transform.position);
            controller.agent.isStopped = true;
            controller.agent.velocity = Vector3.zero;
            if(valueName != null)
            {
                controller.anim.SetFloat(valueName, 0);
            }
        }
    }
    protected float RandomTime(Vector2 vector2)
    {
        float min = vector2.x < vector2.y ? vector2.x : vector2.y;
        float max = vector2.y > vector2.x ? vector2.y : vector2.x;
        return UnityEngine.Random.Range(min, max);
    }
    public float GetAnimNormalTime { get { return controller.anim.GetCurrentAnimatorStateInfo(0).normalizedTime; } }
    public virtual void Attack() { }
    public void ClipOneShot(AudioClip clip)
            => controller.audio.PlayOneShot(clip);
    public virtual void StartClip()
    { }
}

public class MonsterAtckState : BaseState<MonsterEnum.AttackState>
{
    //public Vector3 ForwardToTargetDirection 
    //{
    //    get 
    //    {
    //        if (controller.Target == null)
    //            return Vector3.zero;
    //        Vector3 toTargetVector = controller.Target.position - Transform.position;
    //        Vector3 relativeVector = Quaternion.Euler(0, -Transform.eulerAngles.y, 0) * toTargetVector;
    //        return Transform.forward * relativeVector.magnitude;
    //    }
    //}
    public MonsterStateMachineAttack controller { get; protected set; }
    public bool isTransition = false;
    public IEnumerator routine;
    [HideInInspector] public string animClipName;
    public Transform Transform { get { return controller.ownerState.transform; } }
    public Rigidbody Rigidbody { get { return controller.ownerState.controller.rigid; } }
    public float GetAnimNormalTime { get { return controller.ownerState.GetAnimNormalTime; } }
    public void SetController(MonsterStateMachineAttack _controller)
        => controller = _controller;
    public override void Enter()
    {
        isTransition = false;
        EnterAnimation();
        //StartCoroutine(Finish());
    }
    IEnumerator Finish()
    {
        yield return controller.ownerState.controller.anim.GetCurrentAnimatorStateInfo(0).length;
        isTransition = true;
    }
    public virtual void EnterAnimation() { }
    public override void Transition()   {}
    public override void Exit() { }
    public void SetAnimationClipName(string animName)
    => animClipName = animName;
    public Coroutine StartCoroutine(IEnumerator routine)
        => controller.ownerState.controller.StartCoroutine(routine);
    public void StoptCoroutine(Coroutine coroutine)
        => controller.ownerState.controller.StopCoroutine(coroutine);
    public void ChangeAnimation(string animName, float transitionNormal = 0.2f)
        => controller.ownerState.controller.anim.CrossFade(animName, transitionNormal);

    protected bool CurrentAnimIsFinish(float value = 1)
        => controller.ownerState.controller.anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= value;
    public virtual void Attack() { }
    public void SetRoutine(IEnumerator _routine)
        => this.routine = _routine;
    public virtual void StartClip() { }
}
