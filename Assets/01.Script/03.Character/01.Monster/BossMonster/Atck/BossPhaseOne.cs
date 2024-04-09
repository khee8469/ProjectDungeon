using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossPhaseOne : MonsterState
{
    [SerializeField] float swingDis;
    [SerializeField] float razerDis;
    [SerializeField] float earthDis;

    BossMonsterAtckRazer razer;
    BossMonsterAtckEarthQuake earthQuake;
    BossMonsterAtckRightSwing rightSwing;
    BossMonsterAtckLeftSwing leftSwing;
    BossMonsterAtckSwing swing;

    MonsterStateMachineAttack atckController;
    
    bool isSetting = false;

    bool isRazerReady;
    bool isEarthQuakeReay;

    void SetState()
    {
        isSetting = true;
        if (atckController == null)
            atckController = new MonsterStateMachineAttack();
        atckController.AddState(MonsterEnum.AttackState.LeftSwing, leftSwing);
        atckController.AddState(MonsterEnum.AttackState.RightSwing, rightSwing);
        atckController.AddState(MonsterEnum.AttackState.Swing, swing);
        atckController.AddState(MonsterEnum.AttackState.Razer, razer);
        atckController.AddState(MonsterEnum.AttackState.EarthQuake, earthQuake);
        razer.SetRoutine(RazerCool());
        earthQuake.SetRoutine(EarthQuakeCool());
    }
    public override void Enter()
    {
        base.Enter();
        if (isSetting == false)
            SetState();
        SelectAtckState();
    }
    void SelectAtckState()
    {
        Vector3 forwardToTargetDir = transform.ForwardToTargetDirection(controller.target);

        float sideLength = forwardToTargetDir.normalized.x > 0 ? forwardToTargetDir.normalized.x : forwardToTargetDir.normalized.x * -1;
        float forwardLength = forwardToTargetDir.z;

        if (forwardLength >= razerDis)
        {
            isRazerReady = false;

        }
        else if (forwardLength <= earthDis)
        {
            isEarthQuakeReay = false;
        }
        else
        {
            atckController.Start(MonsterEnum.AttackState.Swing);
        }
    }
    public override void EnterAnimation()
    {
        base.EnterAnimation();
    }
    public override void Update()
    {
        atckController.Update();
    }
    public IEnumerator EarthQuakeCool()
    {
        if (isEarthQuakeReay == false)
            yield break;
        yield return new WaitForSeconds(3);
        isEarthQuakeReay = true;
    }
    public IEnumerator RazerCool()
    {
        if (isRazerReady == false)
            yield break;
        yield return new WaitForSeconds(3);
        isRazerReady = true;
    }
    public override void Attack()
        => atckController.Attack();
    public override void Exit()
    {
        base.Exit();
    }
    public override void ChangeState()
    {
        base.ChangeState();
        ChangeState(MonsterEnum.BaseState.Chase);
    }
}