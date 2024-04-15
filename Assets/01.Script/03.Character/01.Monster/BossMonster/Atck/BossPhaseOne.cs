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

    [SerializeField] BossMonsterAtckRazer razer;
    [SerializeField] BossMonsterAtckEarthQuake earthQuake;
    [SerializeField] BossMonsterAtckRightSwing rightSwing;
    [SerializeField] BossMonsterAtckLeftSwing leftSwing;
    [SerializeField] BossMonsterAtckSwing swing;

    MonsterStateMachineAttack atckController;
    
    bool isSetting = false;

    bool isRazerReady;
    bool isEarthQuakeReay;

    void SetState()
    {
        isSetting = true;
        if (atckController == null)
            atckController = new MonsterStateMachineAttack();
        atckController.SetBaseState(this);
        SetState(MonsterEnum.AttackState.LeftSwing, leftSwing);
        SetState(MonsterEnum.AttackState.RightSwing, rightSwing);
        //SetState(MonsterEnum.AttackState.Swing, swing);
        //SetState(MonsterEnum.AttackState.Razer, razer);
        //SetState(MonsterEnum.AttackState.EarthQuake, earthQuake);
        //razer.SetRoutine(RazerCool());
        //earthQuake.SetRoutine(EarthQuakeCool());
    }
    void SetState(MonsterEnum.AttackState atckEnum, MonsterAtckState  state)
    {
        atckController.AddState(atckEnum, state);
        state.SetController(atckController);
    }
    public override void Enter()
    {
        if (isSetting == false)
            SetState();
        base.Enter();

        SelectAtckState();
    }
    void SelectAtckState()
    {
        Vector3 forwardToTargetDir = transform.ForwardToTargetDirection(controller.target.target);

        float sideLength = forwardToTargetDir.normalized.x > 0 ? forwardToTargetDir.normalized.x : forwardToTargetDir.normalized.x * -1;
        float forwardLength = forwardToTargetDir.z;

        if (forwardLength >= razerDis)
        {
            if(isRazerReady)
            {
                Debug.Log("Razer");
                return;
            }

        }
        if (forwardLength <= earthDis)
        {
            if(isEarthQuakeReay)
            {
                Debug.Log("EarthQuake");
                return;
            }
        }
        atckController.Start(MonsterEnum.AttackState.Swing);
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
        isEarthQuakeReay = false;
        yield return new WaitForSeconds(3);
        isEarthQuakeReay = true;
    }
    public IEnumerator RazerCool()
    {
        if (isRazerReady == false)
            yield break;
        isRazerReady = false;
        yield return new WaitForSeconds(3);
        isRazerReady = true;
    }
    public override void Attack()
        => atckController.Attack();
    public override void StartClip()
        => atckController.StartAudio();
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