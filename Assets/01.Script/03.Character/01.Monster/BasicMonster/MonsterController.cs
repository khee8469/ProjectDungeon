using System.Numerics;
using UnityEngine;
using UnityEngine.AI;

public abstract class MonsterController : MonoBehaviour, IDamagable
{
    [field: SerializeField] public MonsterStateMachineBase fsm { get; protected set; }
    [field: SerializeField] public Transform atckPos { get; protected set; }
    [field: SerializeField] public float moveSpeed { get; protected set; }
    [field: SerializeField] public ulong hp { get; protected set; }
    [field: SerializeField] public int Phase { get; protected set; }
    public Rigidbody rigid { get; protected set; }
    public AudioSource audio { get; protected set; }
    public NavMeshAgent agent { get; protected set; }
    [field: SerializeField] public CharacterTargetManager target { get; protected set; }
    public Animator anim { get; protected set; }
    public BattleRoom battleRoom { get; protected set; }
    [SerializeField] protected ulong damage = 2;
    public ulong MaxHp { get; protected set; }
    public int layer { get; private set; }
    public bool IsDeath
    {
        get
        {
            return death;
        }
        set
        {
            death = value;
            Destroy(gameObject, RemoveTime);
        }
    }
    public float RemoveTime { get; set; }
    [SerializeField]bool death;
    public void DebugLog(string msg) => Debug.Log(msg);
    protected virtual void Awake()
    {
        GetControllerComponent();
        layer = 1 << LayerMask.NameToLayer("Player");
        AddState();
    }
    public GameObject CopyObj(GameObject prefab)
        => Instantiate(prefab);
     void GetControllerComponent()
    {
        fsm = new MonsterStateMachineBase();
        anim = GetComponent<Animator>();
        audio = GetComponentInChildren<AudioSource>();
        if (rigid == null)
            rigid = GetComponent<Rigidbody>();
        agent = GetComponent<NavMeshAgent>();
    }
    protected virtual void Start()
    {
        ReadData();
        agent.speed = moveSpeed;
        fsm.Start(MonsterEnum.BaseState.Idle);
    }
    protected abstract void ReadData();
    protected void SetState(MonsterEnum.BaseState monsterEnum, MonsterState state)
    {
        state.SetStateMachine(fsm);
        state.SetController(this);
        fsm.AddState(monsterEnum, state);
    }
    protected abstract void AddState();
    public virtual void SetTarget(BattleRoom _battleRoom)
    {
        target = CharacterTargetManager.instance;
        battleRoom = _battleRoom;
        agent.SetDestination(target.target.transform.position);
        fsm.ChangeState(MonsterEnum.BaseState.Chase);
    }

    protected virtual void Update()
    {
        if (IsDeath == false)
            fsm.Update();
    }
    public abstract void Attack();
    public abstract void TakeDamage(ulong damage, int strength);
    public void StartAudio() { fsm.StartAudio(); }
}
