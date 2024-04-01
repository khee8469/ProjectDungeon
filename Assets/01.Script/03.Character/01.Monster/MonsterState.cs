using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterState : BaseState<MonsterEnum.BaseState>
{
    protected MonsterController controller;
    public Transform transform 
    { 
        get { return controller.transform; } 
    }
    [HideInInspector] public bool isTransition = false;
    public void SetController(MonsterController _controller) => controller = _controller;
    public override void Enter()
    {
        isTransition = false;
        EnterAnimation();
    }
    public override void Exit() {   }
    public override void Transition()
    {
        if(isTransition)
            ChangeState();
    }
    public virtual void ChangeState()   { }
    public virtual void EnterAnimation() { }

    protected bool CurrentAnimIsFinish()
    {
        return controller.anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1;
    }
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
    protected float RandomTime(Vector2 vector2)
    {
        float min = vector2.x < vector2.y ? vector2.x : vector2.y;
        float max = vector2.y > vector2.x ? vector2.y : vector2.x;
        return UnityEngine.Random.Range(min, max);
    }
}
