using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.AI;

public class BasicMonsterController : MonsterController
{
    [SerializeField] Material[] mats;
    [SerializeField] MonsterIdle Idle;
    [SerializeField] MonsterChase Chase;
    [SerializeField] MonsterHit Hit;
    [SerializeField] MonsterStun Stun;
    [SerializeField] MonsterDead Dead;
    [SerializeField] MonsterAtck Atck;
    [SerializeField] protected float atckRadius;
    protected override void AddState()
    {
        SetState(MonsterEnum.BaseState.Idle, Idle);
        SetState(MonsterEnum.BaseState.Chase, Chase);
        SetState(MonsterEnum.BaseState.Hit, Hit);
        SetState(MonsterEnum.BaseState.Die, Dead);
        SetState(MonsterEnum.BaseState.Atck, Atck);
        SetState(MonsterEnum.BaseState.Stun, Stun);
    }
    protected override void Start()
    {
        base.Start();
    }
    protected override void ReadData()
    {
        moveSpeed = Manager.Data.GameData.basicMonster.GetSpeed(0);
        MaxHp = Manager.Data.GameData.basicMonster.GetHp(0);
        hp = MaxHp;
    }
    public override void Attack()
    {
        Collider[] collider = Physics.OverlapSphere(atckPos.position, atckRadius, layer);

        for (int i = 0; i < collider.Length; i++)
        {
            IDamagable pcdam = collider[i].GetComponent<IDamagable>();
            if (pcdam == null)
                continue;
            pcdam.TakeDamage(damage);
        }
    }

    public override void TakeDamage(ulong damage, int strength)
    {
        if (target == null || battleRoom == null)
            return;
        if (IsDeath)
            return;
        ulong normalHp = hp / MaxHp;
        hp -= damage;
        ulong currentHp = hp / MaxHp;
        if (hp <= 0)
        {
            fsm.ChangeState(MonsterEnum.BaseState.Die);
        }
        else
        {
            if (normalHp - currentHp >= 0.2f)
                fsm.ChangeState(MonsterEnum.BaseState.Stun);
            else
                fsm.ChangeState(MonsterEnum.BaseState.Hit);
        }

    }


}
