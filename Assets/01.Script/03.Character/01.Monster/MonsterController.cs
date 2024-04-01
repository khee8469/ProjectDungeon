using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.HID;

public class MonsterController : MonoBehaviour
{
    [field : SerializeField]public MonsterStateMachineBase fsm { get; protected set; }
    SphereCollider sensor;
    public Rigidbody rigid { get; protected set; }
    public Collider target { get; protected set; }
    public Animator anim { get; private set; }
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
        sensor = gameObject.GetOrAddComponent<SphereCollider>();
        sensor.isTrigger = true;
        rigid = GetComponent<Rigidbody>();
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

    public void SetSensorRadius(float radius)
    {
        if(sensor != null)
            sensor.radius = radius;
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
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
            target = other;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
            target = null;
    }
    [SerializeField] float checkDistance;
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.forward * checkDistance + transform.position);
    }
}
