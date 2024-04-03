using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class MonsterState : BaseState<MonsterEnum.BaseState>
{
    public MonsterController controller { get; protected set; }
    [HideInInspector] public string animClipName;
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
    public void ChangeFloatValue(float value)
        => controller.anim.SetFloat("Locomotion", value);
    public void ChangeAnimation(string animName, float transitionNormal = 0.2f)
        => controller.anim.CrossFade(animName, transitionNormal);

    protected bool CurrentAnimIsFinish(float value = 1)
        => controller.anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= value;
    protected Coroutine StartCoroutine(IEnumerator routine)
    {
        if (controller != null)
            return controller.StartCoroutine(routine);
        return null;
    }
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
                controller.agent.SetDestination(controller.target.position);
                if (controller.agent.isStopped)
                    controller.agent.isStopped = false;
            }
        }

    }
    protected void StopMoveAgent()
    {
        if (controller != null)
            if (controller.target != null)
            {
                controller.agent.SetDestination(controller.transform.position);
                controller.agent.isStopped = true;
                controller.agent.velocity = Vector3.zero;
                ChangeFloatValue(0);
            }
    }
    protected float RandomTime(Vector2 vector2)
    {
        float min = vector2.x < vector2.y ? vector2.x : vector2.y;
        float max = vector2.y > vector2.x ? vector2.y : vector2.x;
        return UnityEngine.Random.Range(min, max);
    }

}
public class MonsterAtckState : BaseState<MonsterEnum.AttackState>
{
    public MonsterStateMachineAttack controller { get; protected set; }
    public bool isTransition = false;
    [HideInInspector] public string animClipName;
    public void SetController(MonsterStateMachineAttack _controller)
        => controller = _controller;
    public override void Enter()
    {
        isTransition = false;
        EnterAnimation();
    }
    public void SetAnimationClipName(string animName) => animClipName = animName;
    public virtual void EnterAnimation() { }
    public override void Transition()   {}
    public override void Exit() { }
    public void ChangeAnimation(string animName, float transitionNormal = 0.2f)
        => controller.ownerState.controller.anim.CrossFade(animName, transitionNormal);

    protected bool CurrentAnimIsFinish(float value = 1)
        => controller.ownerState.controller.anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= value;

}
