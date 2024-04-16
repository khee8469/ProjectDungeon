using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.XR;

public class BasicMonsterController : MonsterController
{
    [SerializeField] AudioClip[] startClip;
    [SerializeField] int def;
    [SerializeField] Material[] mats;
    [SerializeField] MonsterIdle Idle;
    [SerializeField] MonsterChase Chase;
    [SerializeField] MonsterHit Hit;
    [SerializeField] MonsterStun Stun;
    [SerializeField] MonsterDead Dead;
    [SerializeField] MonsterAtck Atck;
    [SerializeField] protected float atckRadius;
    BasicMonsterUI hpUI;
    //[SerializeField] PlayerController controller;
    

    [SerializeField] new ulong MaxHp;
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
        hpUI = GetComponent<BasicMonsterUI>();
        hpUI.SetUIHp(1);

        //controller = GameObject.FindGameObjectWithTag("Plyaer").GetComponent<PlayerController>();
    }
    public override void SetTarget(BattleRoom _battleRoom)
    {
        base.SetTarget(_battleRoom);
        //auido.PlayOneShot(UnityEngine.)
    }
    protected override void ReadData()
    {
        moveSpeed = Manager.Data.GameData.basicMonster.GetSpeed(0);
        MaxHp = Manager.Data.GameData.basicMonster.GetHp(0);
        damage = Manager.Data.GameData.basicMonster.GetAttack(0);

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
        float normalHp = hp /(float) MaxHp;
        ulong beforeHp = hp;
        damage = damage - (ulong)def;
        hp -= damage;


        /*Vector3 screenPosition = Camera.main.WorldToScreenPoint(transform.position);
        TextMeshProUGUI txt = Instantiate(controller.UIData.DamageTxt, screenPosition, Quaternion.identity, controller.DamageTextParent);
        txt.text = $"{damage}";*/

        Debug.Log($"{damage}");

        ulong afterHp = hp;
        float currentHp = hp /(float) MaxHp;
        hpUI.SetUIHp(currentHp);
        SetDamageUI((int)damage);


        if (hp == 0 || beforeHp < afterHp)
        {
            hpUI.SetUIHp(0);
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
