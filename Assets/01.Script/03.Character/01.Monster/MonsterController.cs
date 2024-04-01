using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.HID;

public class MonsterController : MonoBehaviour
{
    [field : SerializeField]public MonsterStateMachineBase fsm { get; protected set; }
    public NavMeshAgent agent { get; protected set;  }
    public Rigidbody rigid { get; protected set; }
    public Collider target { get; protected set; }
    public Animator anim { get; private set; }
    public BattleRoom battleRoom { get; private set; }
    [field: SerializeField] public float moveSpeed { get; private set; }
    
    public bool IsDeath { get; set; }

    [SerializeField] MonsterIdle Idle;
    [SerializeField] MonsterAround Around;
    [SerializeField] MonsterChase Chase;
    [SerializeField] MonsterHit Hit;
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
        SetState(MonsterEnum.BaseState.Around, Around);
        SetState(MonsterEnum.BaseState.Chase, Chase);
        SetState(MonsterEnum.BaseState.Hit, Hit);
        SetState(MonsterEnum.BaseState.Die, Dead);
        SetState(MonsterEnum.BaseState.Atck, Atck);
    }

    public void SetTarget(Collider _target, BattleRoom _battleRoom)
    {
        target = _target;
        battleRoom = _battleRoom;
        agent.SetDestination(_target.transform.position);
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


    [SerializeField] float checkDistance;
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.forward * checkDistance + transform.position);
    }
}
