using System.Collections;
using UnityEngine;
using static ResourceManager;

public class PlayerController : MonoBehaviour, IInputLimitable, IInteractor, IDamagable
{
    public enum MoveState { Idle, Run, Rolling, Interacting, Attack, Skill, Change, Die }

    private BaseStateMachine<MoveState> stateMachine;

    private Animator animator;
    public Animator Animator { get { return animator; } }

    private PlayerMove playerMove;
    public PlayerMove PlayerMove { get { return playerMove; } }

    private PlayerAttack playerAttack;
    public PlayerAttack PlayerAttack { get { return playerAttack; } }

    [SerializeField] private LayerMask groundMask;
    public LayerMask GroundMask { get { return groundMask; } }

    [SerializeField] private LayerMask bulletTargetMask;
    public LayerMask BulletTargetMask { get { return bulletTargetMask; } }

    private Vector3 playerCurPos;
    public Vector3 PlayerCurPos { get { return playerCurPos; } }

    private bool interacting;
    public bool Interacting { get { return interacting; } set { interacting = value; } }

    [Header("PlayerState")]
    public int hp;
    public int damage;
    public int defense;
    public float critical;
    public float criticalDamage;
    public float moveSpeed;
    public float range;
    public float areaRange { get; private set; }
    public float projectileSpeed;
    public float attackCoolTime;
    public int curStack;


    [Header("Skill_1")]
    public int damageSkill_1;
    public float rangeSkill_1;
    public float areaRangeSkill_1;
    //public Vector3 createPosSkill_1;
    public float projectileSpeedSkill_1;
    public int maxStackSkill_1;
    public float coolTimeSkill_1;
    /*public float preDelaySkill_1;
    public float backDelaySkill_1;
    public Animator animatorSkill_1;*/


    [Header("Skill_2")]
    public int damageSkill_2;
    public float rangeSkill_2;
    public float areaRangeSkill_2;
    //public Vector3 createPosSkill_2;
    public float projectileSpeedSkill_2;
    public int maxStackSkill_2;
    public float coolTimeSkill_2;
    /*public float preDelaySkill_2;
    public float backDelaySkill_2;
    public Animator animatorSkill_2;*/




    private void Awake()
    {
        Manager.Data.NewData();

        stateMachine = new BaseStateMachine<MoveState>();
        animator = GetComponent<Animator>();
        playerMove = GetComponent<PlayerMove>();
        playerAttack = GetComponent<PlayerAttack>();

        //상태클래스들에 상태머신지정, 상태머신 해시테이블에 저장
        stateMachine.AddState(MoveState.Idle, new PlayerIdleState(this));
        stateMachine.AddState(MoveState.Run, new PlayerRunState(this));
        stateMachine.AddState(MoveState.Rolling, new PlayerRollingState(this));
        stateMachine.AddState(MoveState.Interacting, new PlayerInteractingState(this));
        stateMachine.AddState(MoveState.Attack, new PlayerAttackState(this));
        stateMachine.AddState(MoveState.Die, new PlayerDieState(this));

        //초기상태설정
        stateMachine.Start(MoveState.Idle);

        //리소시스데이터 딕셔너리에 플레이어 데이터 저장
        PlayerData playerData0 = Manager.Resource.Load<PlayerData>
            (ResourceType.Data, "Data/Player/MirrorData");
        PlayerData playerData1 = Manager.Resource.Load<PlayerData>
            (ResourceType.Data, "Data/Player/Player2Data");
        PlayerData playerData2 = Manager.Resource.Load<PlayerData>
            (ResourceType.Data, "Data/Player/Player3Data");



        //리소시스데이터에서 플레이어데이터 리스트에 저장
        Manager.Data.GameData.SetPlayerData(playerData0);
        Manager.Data.GameData.SetPlayerData(playerData1);
        Manager.Data.GameData.SetPlayerData(playerData2);

        PlayerData usedPlayerCharacterData = Manager.Data.GameData.GetPlayerData(0);

        hp = usedPlayerCharacterData.Hp;
        damage = usedPlayerCharacterData.Damage;
        defense = usedPlayerCharacterData.Defense;
        critical = usedPlayerCharacterData.Critical;
        criticalDamage = usedPlayerCharacterData.CiriticalDamage;
        moveSpeed = usedPlayerCharacterData.MoveSpeed;
        range = usedPlayerCharacterData.Range;
        areaRange = usedPlayerCharacterData.AreaRange;
        projectileSpeed = usedPlayerCharacterData.ProjectileSpeed;
        attackCoolTime = usedPlayerCharacterData.AttackCoolTime;
        curStack = usedPlayerCharacterData.CurStack;


        damageSkill_1 = usedPlayerCharacterData.DamageSkill_1;
        rangeSkill_1 = usedPlayerCharacterData.RangeSkill_1;
        areaRangeSkill_1 = usedPlayerCharacterData.AreaRangeSkill_1;
        //createPosSkill_1 = usedPlayerCharacterData.CreatePosSkill_1;
        projectileSpeedSkill_1 = usedPlayerCharacterData.ProjectileSpeedSkill_1;
        maxStackSkill_1 = usedPlayerCharacterData.MaxStackSkill_1;
        coolTimeSkill_1 = usedPlayerCharacterData.CoolTimeSkill_1;
        /*preDelaySkill_1 = usedPlayerCharacterData.PreDelaySkill_1;
        backDelaySkill_1 = usedPlayerCharacterData.BackDelaySkill_1;
        animatorSkill_1 = usedPlayerCharacterData.AnimatorSkill_1;*/


        damageSkill_2 = usedPlayerCharacterData.DamageSkill_2;
        rangeSkill_2 = usedPlayerCharacterData.RangeSkill_2;
        areaRangeSkill_2 = usedPlayerCharacterData.AreaRangeSkill_2;
        //createPosSkill_2 = usedPlayerCharacterData.CreatePosSkill_2;
        projectileSpeedSkill_2 = usedPlayerCharacterData.ProjectileSpeedSkill_2;
        maxStackSkill_2 = usedPlayerCharacterData.MaxStackSkill_2;
        coolTimeSkill_2 = usedPlayerCharacterData.CoolTimeSkill_2;
        /*preDelaySkill_2 = usedPlayerCharacterData.PreDelaySkill_2;
        backDelaySkill_2 = usedPlayerCharacterData.BackDelaySkill_2;
        animatorSkill_2 = usedPlayerCharacterData.AnimatorSkill_2;*/
    }

    private void Start()
    {

    }

    //케릭터 활성화 될때마다 교체하는?
    private void OnEnable()
    {
        //플레이어 0.5초마다 위치 저장
        StartCoroutine(PlayerPos());

        /*PlayerDatas usedPlayerCharacterData = Manager.Data.GameData.GetPlayerData(charterNumber);

        hp = usedPlayerCharacterData.Hp;
        damage = usedPlayerCharacterData.Damage;
        defense = usedPlayerCharacterData.Defense;
        critical = usedPlayerCharacterData.Critical;
        criticalDamage = usedPlayerCharacterData.CiriticalDamage;
        moveSpeed = usedPlayerCharacterData.MoveSpeed;*/
    }



    private void Update()
    {
        stateMachine.Update();
    }

    //
    public void InputLimitEnter()
    {
        PlayerMove.enabled = false;
    }

    public void InputLimitCancle()
    {
        PlayerMove.enabled = true;
    }

    IEnumerator PlayerPos()
    {
        playerCurPos = transform.position;
        yield return new WaitForSeconds(0.5f);
    }

    public void TakeDamage(int damage)
    {
        hp -= damage;
    }
}





