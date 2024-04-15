using System.Collections;
using System.Collections.Generic;
using TMPro;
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

    /*[SerializeField] TextMeshProUGUI damageTxt;
    [SerializeField] GameObject damageTextParent;*/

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
        /*float a = 1;
        StartCoroutine(LerpSlide(a));*/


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

    /*IEnumerator LerpSlide(float a)
    {
        Debug.Log(2);
        float time = 0;
        //텍스트 생성
        TextMeshProUGUI txt = Instantiate(damageTxt, transform.position, Quaternion.identity);
        txt.transform.SetParent(damageTextParent.transform, true);
        txt.text = $"{(ulong)(damage / a)}";
        Destroy(txt, 1f);

        //텍스트 이동
        while (time < 1)
        {
            Debug.Log(3);
            time += Time.deltaTime / 1f;
            //txt.transform.position = Vector3.Lerp(uiData.DamageTxtStart.position, uiData.DamageTxtEnd.position, time);

            yield return null;
        }
    }*/
}
