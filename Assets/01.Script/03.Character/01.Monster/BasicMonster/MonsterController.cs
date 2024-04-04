using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.HID;

public class MonsterController : MonoBehaviour, IDamagable
{
    [field : SerializeField]public MonsterStateMachineBase fsm { get; protected set; }
    [field : SerializeField]public Transform atckPos { get; private set; }
    public NavMeshAgent agent { get; protected set;  }
    public Rigidbody rigid { get; protected set; }
    public Transform target { get; protected set; }
    public Animator anim { get; private set; }
    public BattleRoom battleRoom { get; private set; }
    [field: SerializeField] public float moveSpeed { get; private set; }

    public bool death;
    public bool IsDeath 
    { 
        get 
        { 
            return death; 
        } 
        set 
        { 
            death = value; 
            Destroy(gameObject, 3f); 
        } 
    }
    [field :SerializeField] public int hp { get; private set; }
    public int MaxHp { get; private set; }
    [SerializeField] Material[] mats;
    [SerializeField] MonsterIdle Idle;
    [SerializeField] MonsterChase Chase;
    [SerializeField] MonsterHit Hit;
    [SerializeField] MonsterStun Stun;
    [SerializeField] MonsterDead Dead;
    [SerializeField] MonsterAtck Atck;
    [SerializeField] float atckRadius;
    [SerializeField] float damage = 2;
    int layer;
    protected virtual void Awake()
    {
        GetControllerComponent();
        SetAddFSMState();
        fsm.Start(MonsterEnum.BaseState.Idle);

        hp = MaxHp;
        layer = 1 << LayerMask.NameToLayer("Player");
    }
    protected virtual void  Start()
    {
        MaxHp = 10;
        MaxHp = Manager.Data.GameData.basicMonster.GetHp(1);
        damage = Manager.Data.GameData.basicMonster.GetAttack(1);
        agent.speed = Manager.Data.GameData.basicMonster.GetSpeed(1);
        int num = UnityEngine.Random.Range(0,5);
        string matName = Manager.Data.GameData.basicMonster.GetMaterial(num);
        for (int i = 0; i < mats.Length; i++)
        {
            if (mats[i].name.Equals(matName))
            {
                GetComponentInChildren<Renderer>().material = mats[i];
                break;
            }
        }
    }
    void GetControllerComponent()
    {
        fsm = new MonsterStateMachineBase();
        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody>();
        agent = GetComponent<NavMeshAgent>();
    }
    void SetAddFSMState()
    {
        SetState(MonsterEnum.BaseState.Idle, Idle);
        SetState(MonsterEnum.BaseState.Chase, Chase);
        SetState(MonsterEnum.BaseState.Hit, Hit);
        SetState(MonsterEnum.BaseState.Die, Dead);
        SetState(MonsterEnum.BaseState.Atck, Atck);
        SetState(MonsterEnum.BaseState.Stun, Stun);
    }

    public void SetTarget(Transform _target, BattleRoom _battleRoom)
    {
        target = _target;
        battleRoom = _battleRoom;
        agent.SetDestination(_target.transform.position);
        fsm.ChangeState(MonsterEnum.BaseState.Chase);
    }
    protected void SetState(MonsterEnum.BaseState monsterEnum , MonsterState state)
    {
        state.SetStateMachine(fsm);
        state.SetController(this);
        fsm.AddState(monsterEnum, state);
    }
    protected void Update()
    {
        if (IsDeath)
            return;
        fsm.Update();
    }
    public void Attack()
    {
        Collider[] collider = Physics.OverlapSphere(atckPos.position, atckRadius, layer);

        for (int i = 0; i < collider.Length; i++)
        {
            IDamagable pcdam = collider[i].GetComponent<IDamagable>();
            if (pcdam == null)
                continue;
            pcdam.TakeDamage((int)damage);
        }

    }

    public void TakeDamage(int damage)
    {
        if (target == null || battleRoom == null)
            return;
        if (death)
            return;
        float normalHp = hp / (float)MaxHp;
        hp -= damage;
        float currentHp = hp / (float)MaxHp;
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
