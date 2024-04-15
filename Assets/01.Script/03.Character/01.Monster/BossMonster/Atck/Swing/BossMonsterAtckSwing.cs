using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class BossMonsterAtckSwing : MonsterState
{
    [SerializeField] float leftDistance;
    [SerializeField] float rightDistance;
    [SerializeField] float widthDistance;
    MonsterStateMachineAttack attack;
    [SerializeField] BossMonsterAtckLeftSwing left;
    [SerializeField] BossMonsterAtckRightSwing right;
    public bool Check()
    {
        Vector3 dir = transform.ForwardToTargetDirection(controller.target.target);
        if(dir.sqrMagnitude == 0)
            return false;
        if ((dir.x > 0 ? dir.x : dir.x * -1) >= widthDistance)
            return false;
        if(dir.z > 0 )
        {
            if(dir.x < 0 && dir.z < leftDistance)
            {
                attack.Start(MonsterEnum.AttackState.LeftSwing);
                return true;
            }
            else if(dir.x > 0 && dir.z < rightDistance)
            {
                attack.Start(MonsterEnum.AttackState.RightSwing);
                return true;
            }
        }
        return false;
    }
    public override void StartClip()
    {
        base.StartClip();
        attack.StartAudio();
    }
    public override void Update()
    {
        if(isTransition == false)
        {
            base.Update();
            attack.Update();
        }
    }
    public override void Attack()
    {
        base.Attack();
        attack.Attack();
    }
    public override void ChangeState()
    {
        base.ChangeState();
        ChangeState(MonsterEnum.BaseState.Chase);
    }
    public override void Enter()
    {
        if(attack == null)
        {
            attack = new MonsterStateMachineAttack();
            attack.SetBaseState(this);
            SetState(MonsterEnum.AttackState.LeftSwing, left);
            SetState(MonsterEnum.AttackState.RightSwing, right);
        }
        if (Check() == false)
        {
            isTransition = true;
        }
        else
        {
            isTransition = false;
            StopMoveAgent();
        }
    }
    void SetState(MonsterEnum.AttackState _enum, MonsterAtckState _state)
    {
        _state.SetController(attack);
        attack.AddState(_enum, _state);
    }
}
