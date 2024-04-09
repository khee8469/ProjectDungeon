using Cinemachine;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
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

    private PlayerCamera playerCamera;
    public PlayerCamera PlayerCamera { get {  return playerCamera; } }

    [SerializeField] private LayerMask groundMask;
    public LayerMask GroundMask { get { return groundMask; } }

    private Vector3 playerCurPos;
    public Vector3 PlayerCurPos { get { return playerCurPos; } }

    [SerializeField] private Transform baseRolling;
    public Transform BaseRolling { get { return baseRolling; } }

    public GameObject player1;
    public GameObject player2;

    //상호작용상태 확인용
    private bool interacting;
    public bool Interacting { get { return interacting; } set { interacting = value; } }



    [Header("PlayerState")]
    public int hp;
    public float damage;
    public float defense;
    public float critical;
    public float criticalDamage;
    public float moveSpeed;
    public float range;
    public int strength;


    [Header("NormalAttack")]
    public float normalDamagePer;
    public float normalRange;
    public float normalAreaRange { get; private set; }
    public float normalProjectileSpeed;
    public float normalCoolTime;
    public float normalDuration;
    public float normalPreDelay;


    [Header("Skill_1")]
    public float skill_1DamagePer;
    public float skill_1Range;
    public float skill_1AreaRange;
    public float skill_1ProjectileSpeed;
    public int skill_1CurStack;
    public int skill_1MaxStack;
    public float skill_1CoolTime;
    public float skill_1Duration;
    public float skill_1PreDelay;


    [Header("Skill_2")]
    public float skill_2DamagePer;
    public float skill_2Range;
    public float skill_2AreaRange;
    public float skill_2ProjectileSpeed;
    public int skill_2CurStack;
    public int skill_2MaxStack;
    public float skill_2CoolTime;
    public float skill_2Duration;
    public float skill_2PreDelay;


    [Header("Passive")]
    public float objectDuration;
    public int dimensionCurStack;
    public int dimensionMaxStack;



    private void Awake()
    {
        Manager.Data.NewData();
        groundMask = (1 << LayerMask.NameToLayer("Ground"));
        baseRolling = GetComponentInChildren<Base1>().transform;


        stateMachine = new BaseStateMachine<MoveState>();
        animator = GetComponent<Animator>();
        playerMove = GetComponent<PlayerMove>();
        playerAttack = GetComponent<PlayerAttack>();
        playerCamera = GetComponent<PlayerCamera>();

        //상태클래스들에 상태머신지정, 상태머신 해시테이블에 저장
        stateMachine.AddState(MoveState.Idle, new PlayerIdleState(this));
        stateMachine.AddState(MoveState.Run, new PlayerRunState(this));
        stateMachine.AddState(MoveState.Rolling, new PlayerRollingState(this));
        stateMachine.AddState(MoveState.Interacting, new PlayerInteractingState(this));
        stateMachine.AddState(MoveState.Attack, new PlayerAttackState(this));
        stateMachine.AddState(MoveState.Skill, new PlayerSkillState(this));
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

        //playet state
        hp = usedPlayerCharacterData.Hp;
        damage = usedPlayerCharacterData.Damage;
        defense = usedPlayerCharacterData.Defense;
        critical = usedPlayerCharacterData.Critical;
        criticalDamage = usedPlayerCharacterData.CiriticalDamage;
        moveSpeed = usedPlayerCharacterData.MoveSpeed;
        strength = usedPlayerCharacterData.Strength;


        //player normal attack
        normalDamagePer = usedPlayerCharacterData.NormalDamagePer;
        normalRange = usedPlayerCharacterData.NormalRange;
        normalAreaRange = usedPlayerCharacterData.NormalAreaRange;
        normalProjectileSpeed = usedPlayerCharacterData.NormalProjectileSpeed;
        normalCoolTime = usedPlayerCharacterData.NormalCoolTime;
        normalDuration = usedPlayerCharacterData.NormalDuration;
        normalPreDelay = usedPlayerCharacterData.NormalPreDelay;


        //skill_1
        skill_1DamagePer = usedPlayerCharacterData.Skill_1DamagePer;
        skill_1Range = usedPlayerCharacterData.Skill_1Range;
        skill_1AreaRange = usedPlayerCharacterData.Skill_1AreaRange;
        skill_1ProjectileSpeed = usedPlayerCharacterData.Skill_1ProjectileSpeed;
        skill_1CurStack = usedPlayerCharacterData.Skill_1CurStack;
        skill_1MaxStack = usedPlayerCharacterData.Skill_1MaxStack;
        skill_1CoolTime = usedPlayerCharacterData.Skill_1CoolTime;
        skill_1Duration = usedPlayerCharacterData.Skill_1Duration;
        skill_1PreDelay = usedPlayerCharacterData.Skill_1PreDelay;
        

        //skill_2
        skill_2DamagePer = usedPlayerCharacterData.Skill_2DamagePer;
        skill_2Range = usedPlayerCharacterData.Skill_2Range;
        skill_2AreaRange = usedPlayerCharacterData.Skill_2AreaRange;
        skill_2ProjectileSpeed = usedPlayerCharacterData.Skill_2ProjectileSpeed;
        skill_2CurStack = usedPlayerCharacterData.Skill_2CurStack;
        skill_2MaxStack = usedPlayerCharacterData.Skill_2MaxStack;
        skill_2CoolTime = usedPlayerCharacterData.Skill_2CoolTime;
        skill_2Duration = usedPlayerCharacterData.Skill_2Duration;
        skill_2PreDelay = usedPlayerCharacterData.Skill_2PreDelay;


        //passive
        objectDuration = usedPlayerCharacterData.ObjectDuration;
        dimensionCurStack = usedPlayerCharacterData.DimensionCurStack;
        dimensionMaxStack = usedPlayerCharacterData.DimensionMaxStack;
    }

    //케릭터 활성화 될때마다 교체하는?
    private void OnEnable()
    {
        //플레이어 0.5초마다 위치 저장
        StartCoroutine(PlayerPos());
    }



    private void Update()
    {
        stateMachine.Update();
    }


    private void OnCharacter1(InputValue inputValue)
    {
        if (player1.active == false)
        {
            player1.transform.position = player2.transform.position;
            player1.transform.rotation = player2.transform.rotation;
            player1.GetComponent<PlayerCamera>().xRotation = player2.GetComponent<PlayerCamera>().xRotation;
            player2.transform.GetComponentInChildren<CinemachineVirtualCamera>().Priority = 1;
            player1.SetActive(true);
            player2.SetActive(false);
        }
    }

    private void OnCharacter2(InputValue inputValue)
    {
        if(player2.active == false)
        {
            player2.transform.position = player1.transform.position;
            player2.transform.rotation = player1.transform.rotation;
            player2.GetComponent<PlayerCamera>().xRotation = player1.GetComponent<PlayerCamera>().xRotation;
            player2.transform.GetComponentInChildren<CinemachineVirtualCamera>().Priority = 10;
            player1.SetActive(false);
            player2.SetActive(true);
        }
    }


    //
    public void InputLimitEnter()
    {
        //Debug.Log("제한");
        PlayerMove.enabled = false;
        PlayerCamera.enabled = false;
        PlayerAttack.enabled = false;
    }

    public void InputLimitCancle()
    {
        //Debug.Log("제한해제");
        PlayerMove.enabled = true;
        PlayerCamera.enabled = true;
        PlayerAttack.enabled = true;
    }

    IEnumerator PlayerPos()
    {
        while (true)
        {
            playerCurPos = transform.position;
            yield return new WaitForSeconds(0.5f);
        }
    }

    public void TakeDamage(int damage, int strength)
    {
        hp -= damage;
    }
}





