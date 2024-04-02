using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.HID;

public class MonsterController : MonoBehaviour, IDamagable
{
    [field : SerializeField]public MonsterStateMachineBase fsm { get; protected set; }
    public NavMeshAgent agent { get; protected set;  }
    public Rigidbody rigid { get; protected set; }
    public Transform target { get; protected set; }
    public Animator anim { get; private set; }
    public BattleRoom battleRoom { get; private set; }
    [field: SerializeField] public float moveSpeed { get; private set; }
    
    public bool IsDeath { get; set; }
    public int hp { get; private set; }
    public int MaxHp { get; private set; }

    [SerializeField] MonsterIdle Idle;
    [SerializeField] MonsterChase Chase;
    [SerializeField] MonsterHit Hit;
    //[SerializeField] 
    [SerializeField] MonsterDead Dead;
    [SerializeField] MonsterAtck Atck;
     
    protected virtual void Awake()
    {
        GetControllerComponent();
        SetAddFSMState();
        fsm.Start(MonsterEnum.BaseState.Idle);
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

    public void TakeDamage(int damage)
    {
        float normalHp = hp / (float)MaxHp;
        hp -= damage;
        float currentHp = hp / (float)MaxHp;

        if (normalHp - currentHp >= 0.2f)
            fsm.ChangeState(MonsterEnum.BaseState.Stun);
        else
            fsm.ChangeState(MonsterEnum.BaseState.Hit);
    }
}
