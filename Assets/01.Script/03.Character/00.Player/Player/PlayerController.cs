using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using static ResourceManager;

public partial class PlayerController : MonoBehaviour, IInputLimitable, IInteractor, IDamagable
{
    public enum Character { Mirror, Dimension, }

    [SerializeField] private Character curCharacter;
    public Character CurCharacter { get { return curCharacter; } }
    public enum MoveState { Idle, Run, Rolling, Interacting, Attack, Skill, Change, Die }

    private BaseStateMachine<MoveState> stateMachine;
    public BaseStateMachine<MoveState> StateMachine { get { return stateMachine; } }

    private Animator animator;
    public Animator Animator { get { return animator; } }

    private PlayerMove playerMove;
    public PlayerMove PlayerMove { get { return playerMove; } }

    private PlayerAttack playerAttack;
    public PlayerAttack PlayerAttack { get { return playerAttack; } }

    private PlayerCamera playerCamera;
    public PlayerCamera PlayerCamera { get { return playerCamera; } }

    [SerializeField] private CoolTimeManager coolTimeManager;
    public CoolTimeManager CoolTimeManager { get { return coolTimeManager; } }

    [SerializeField] private AudioManager audioManager;
    public AudioManager AudioManager { get { return audioManager; } }

    [SerializeField] private UIData uiData;
    public UIData UIData { get { return uiData; } }

    [SerializeField] private LayerMask groundMask;
    public LayerMask GroundMask { get { return groundMask; } }

    private UnityEngine.Vector3 playerCurPos;
    public UnityEngine.Vector3 PlayerCurPos { get { return playerCurPos; } }

    [SerializeField] private Transform baseRolling;
    public Transform BaseRolling { get { return baseRolling; } }

    //플레이어 교체용
    public GameObject player1;
    public GameObject player2;

    //상호작용상태 확인용
    [SerializeField] private bool interacting;
    public bool Interacting { get { return interacting; } set { interacting = value; } }
    //디멘션 궁극기 버프
    private bool buff_1;
    public bool Buff_1 { get { return buff_1; } set { buff_1 = value; damage *= 1; } }

    //캔버스부모용
    [SerializeField] private Transform damageTextParent;
    public Transform DamageTextParent { get { return damageTextParent; } }



    [Header("PlayerState")]
    [SerializeField] private ulong curHp;
    public ulong CurHp { get { return curHp; } }

    [SerializeField] private ulong maxHp;
    public ulong MaxHp { get { return maxHp; } }

    public ulong damage;
    public ulong defense;
    public float critical;
    public float criticalDamage;
    public float moveSpeed;
    public float range;
    //public int strength;


    [Header("NormalAttack")]
    public float normalDamagePer;
    public float normalRange;
    public float normalAreaRange { get; private set; }
    public float normalProjectileSpeed;
    public float normalCoolTime;
    public float normalDuration;
    public float normalPreDelay;
    public int normalStrength;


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
    public int skill_1Strength;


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
    public int skill_2Strength;

    //이동제한용
    InputActionAsset actionAssets;
    InputActionMap actionMap;

    [Header("Passive")]
    public float objectDuration;
    //public int dimensionCurStack;

    // 패시브 효과
    [SerializeField] private int dimensionCurStack;
    public int DimensionCurStack
    {
        get { return dimensionCurStack; }
        set
        {
            if (value > dimensionCurStack) { critical += 5; criticalDamage += 0.1f; }
            else if (value < dimensionCurStack) { critical -= 5; criticalDamage -= 0.1f; }
            dimensionCurStack = value;
            //토큰 UI 변경
            uiData.UpdateToken(UIData.CurrentCharacterTokenImg, dimensionCurStack);
        }
    }

    public int dimensionMaxStack;

    //스텟적용
    PlayerData usedPlayerCharacterData;

    private void Awake()
    {
        if (Manager.Data.GameData == null)
        {
            Manager.Data.NewData();
        }

        if(gameObject.name == "Mirror")
            curCharacter = Character.Mirror;
        else if(gameObject.name == "Dimension")
            curCharacter = Character.Dimension;

        groundMask = (1 << LayerMask.NameToLayer("Ground"));
        animator = GetComponent<Animator>();
        playerMove = GetComponent<PlayerMove>();
        playerAttack = GetComponent<PlayerAttack>();
        playerCamera = GetComponent<PlayerCamera>(); 
        actionAssets = GetComponent<PlayerInput>().actions;
        actionMap = actionAssets.FindActionMap("Player");
        baseRolling = GetComponentInChildren<Base1>().transform;
        player1 = GameObject.Find("Mirror");
        player2 = GameObject.Find("Dimension");
        uiData = GameObject.Find("UIController").GetComponent<UIData>();
        coolTimeManager = GameObject.FindWithTag("GameController").GetComponent<CoolTimeManager>();
        //audioManager = GameObject
        stateMachine = new BaseStateMachine<MoveState>();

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
            (ResourceType.Data, "Data/Player/DimensionData");


        //리소시스데이터에서 플레이어데이터 리스트에 저장
        Manager.Data.GameData.SetPlayerData(playerData0);
        Manager.Data.GameData.SetPlayerData(playerData1);

        if (transform.gameObject.name == "Mirror")
        {
            usedPlayerCharacterData = Manager.Data.GameData.GetPlayerData(0);
        }
        else if (transform.gameObject.name == "Dimension")
        {
            usedPlayerCharacterData = Manager.Data.GameData.GetPlayerData(1);
        }

        //playet state
        curHp = usedPlayerCharacterData.CurHp;
        maxHp = usedPlayerCharacterData.MaxHp;
        damage = usedPlayerCharacterData.Damage;
        defense = usedPlayerCharacterData.Defense;
        critical = usedPlayerCharacterData.Critical;
        criticalDamage = usedPlayerCharacterData.CiriticalDamage;
        moveSpeed = usedPlayerCharacterData.MoveSpeed;
        //strength = usedPlayerCharacterData.Strength;


        //player normal attack
        normalDamagePer = usedPlayerCharacterData.NormalDamagePer;
        normalRange = usedPlayerCharacterData.NormalRange;
        normalAreaRange = usedPlayerCharacterData.NormalAreaRange;
        normalProjectileSpeed = usedPlayerCharacterData.NormalProjectileSpeed;
        normalCoolTime = usedPlayerCharacterData.NormalCoolTime;
        normalDuration = usedPlayerCharacterData.NormalDuration;
        normalPreDelay = usedPlayerCharacterData.NormalPreDelay;
        normalStrength = usedPlayerCharacterData.NormalStrength;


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
        skill_1Strength = usedPlayerCharacterData.Skill_1Strength;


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
        skill_2Strength = usedPlayerCharacterData.Skill_2Strength;
        

        //passive
        objectDuration = usedPlayerCharacterData.ObjectDuration;
        DimensionCurStack = usedPlayerCharacterData.DimensionCurStack;
        dimensionMaxStack = usedPlayerCharacterData.DimensionMaxStack;
    }
    Canvas canvas;

    private void Start()
    {
        curHp = maxHp;

        //Cursor.lockState = CursorLockMode.Locked;
        //데이터 받고 비활성화
        if (gameObject.name == "Dimension")
        {
            gameObject.SetActive(false);
        }
        SetData();
        canvas = GetComponentInChildren<Canvas>();
        if (canvas != null)
            canvas.worldCamera = Camera.main;
    }

    private void OnEnable()
    {
        //플레이어 0.5초마다 위치 저장
        StartCoroutine(PlayerPos());
    }


    private void Update()
    {
        stateMachine.Update();


        if(gameObject.activeSelf)
        {
            uiData.SetSkillCool(UIData.SkillType.Character, coolTimeManager.CurChangeTime, coolTimeManager.CharChangeCoolTime);
            uiData.SetSkillCool(UIData.SkillType.Space, coolTimeManager.curRollingTime, coolTimeManager.CharRollingCoolTime);
            uiData.SetSkillCool(UIData.SkillType.Q, playerAttack.mirrorSkill_1Time, skill_1CoolTime);
            uiData.SetSkillCool(UIData.SkillType.E, playerAttack.mirrorSkill_2Time, skill_2CoolTime);
        }

    }

    //케릭터 교체
    private void OnCharacter1()
    {
        if (player1.activeSelf) { return; }

        if (coolTimeManager.charChageOn)
        {
            //위치
            player1.transform.position = player2.transform.position;
            player1.transform.rotation = player2.transform.rotation;
            //카메라
            player1.GetComponent<PlayerCamera>().xRotation = player2.GetComponent<PlayerCamera>().xRotation;

            //활성화
            player1.SetActive(true);
            player2.SetActive(false);
;
            //플레이어 상태, 이동 초기화
            stateMachine.Start(MoveState.Idle);
            player1.GetComponent<PlayerMove>().MoveInput = new UnityEngine.Vector3(0, 0, 0);
            player1.GetComponent<PlayerMove>().MoveInput = new UnityEngine.Vector3(0, 0, 0);

            //체인지 불가상태
            coolTimeManager.charChageOn = false;
            //coolTimeManager.charChangeTime = Time.time;
            //캐릭터 아이콘 체력바 교체..?
            uiData.ChangeCharacter(UIData.CharacterType.Mirror);
            //현재 
            curCharacter = Character.Mirror;
            SwapCharacter(player1);
        }

    }
    private void OnCharacter2()
    {
        if(player2.activeSelf) { return; }

        if (coolTimeManager.charChageOn)
        {
            player2.transform.position = player1.transform.position;
            player2.transform.rotation = player1.transform.rotation;
            player2.GetComponent<PlayerCamera>().xRotation = player1.GetComponent<PlayerCamera>().xRotation;

            player2.SetActive(true);
            player1.SetActive(false);

            stateMachine.Start(MoveState.Idle);
            player2.GetComponent<PlayerMove>().MoveInput = new UnityEngine.Vector3(0, 0, 0);
            player2.GetComponent<PlayerMove>().MoveInput = new UnityEngine.Vector3(0, 0, 0);

            coolTimeManager.charChageOn = false;
            uiData.ChangeCharacter(UIData.CharacterType.Dimension);
            curCharacter = Character.Dimension;
            SwapCharacter(player2);
        }
    }

    

    public void InputLimitEnter()
    {
        //Debug.Log("제한");

        actionMap.Disable();
        PlayerMove.enabled = false;
        PlayerCamera.enabled = false;
        PlayerAttack.enabled = false;
        
    }

    public void InputLimitCancle()
    {
        //Debug.Log("제한해제");
        actionMap.Enable();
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

    public void TakeDamage(ulong damage, int strength)
    {
        //float a = (2000 / (2000 + (float)defense));

        if(curHp > (ulong)(damage ))
        {
            curHp -= (ulong)(damage );       
        }
        else // 데미지 초과시 0
        {
            curHp = 0;
            uiData.Die.gameObject.SetActive(true);
        }
        //맞는 데미지 텍스트 생성
        StartCoroutine(LerpSlide(damage));
    }

    IEnumerator LerpSlide(ulong dam)
    {
        float time = 0;
        //텍스트 생성
        TextMeshProUGUI txt = Instantiate(uiData.DamageTxt, uiData.DamageTxtStart.position, Quaternion.identity);
        txt.transform.SetParent(damageTextParent, true);
        //txt.transform.SetParent(canvas.transform, true);
        txt.text = $"{(ulong)(dam)}";
        //체력바 ui 적용
        uiData.CharacterHPPer = curHp / (float)maxHp;

        //텍스트 이동
        while (time < 1)
        {
            time += Time.deltaTime;    
            txt.transform.position = Vector3.Lerp(uiData.DamageTxtStart.position, uiData.DamageTxtEnd.position, time);

            yield return null;
        }
        Destroy(txt.gameObject, 1f);
    }
}





