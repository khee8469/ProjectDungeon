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
    public bool isTransition = false;
    public void SetController(MonsterController _controller) => controller = _controller;
    public override void Enter() => isTransition = false;
    public override void Exit() {   }
    public override void Transition()
    {
        if(isTransition)
            ChangeState();
    }
    public virtual void ChangeState()   { }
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
        if (coroutine != null)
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
