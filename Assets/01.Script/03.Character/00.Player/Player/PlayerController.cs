using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using static ResourceManager;

public class PlayerController : MonoBehaviour, IInputLimitable, IInteractor
{
    public enum MoveState { Idle, Run, Rolling, Jump, Attack, Skill, Change, Die }
    

    private BaseStateMachine<MoveState> stateMachine;

    private Animator animator;
    public Animator Animator { get { return animator; } }

    private PlayerMove playerMove;
    public PlayerMove PlayerMove { get { return playerMove; } }

    private PlayerAttack playerAttack;
    public PlayerAttack PlayerAttack { get { return playerAttack; } }

    [SerializeField] private LayerMask groundMask;
    public LayerMask GroundMask { get { return groundMask; } }

    /*[SerializeField] private LayerMask bulletTargetMask;
    public LayerMask BulletTargetMask { get { return bulletTargetMask; } }*/

    private Vector3 playerCurPos;
    public Vector3 PlayerCurPos { get { return playerCurPos; } }

    public bool onTrap;

    
    public int hp;
    public int damage;
    public int defense;
    public float critical;
    public float criticalDamage;
    public float moveSpeed;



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
        stateMachine.AddState(MoveState.Jump, new PlayerJumpState(this));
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
        /*Manager.Data.GameData.SetPlayerData(playerData0);
        Manager.Data.GameData.SetPlayerData(playerData1);
        Manager.Data.GameData.SetPlayerData(playerData2);*/
    }



    private void Start()
    {
        /*PlayerData usedPlayerCharacterData = Manager.Data.GameData.GetPlayerData(0);

        hp = usedPlayerCharacterData.Hp;
        damage = usedPlayerCharacterData.Damage;
        defense = usedPlayerCharacterData.Defense;
        critical = usedPlayerCharacterData.Critical;
        criticalDamage = usedPlayerCharacterData.CiriticalDamage;
        moveSpeed = usedPlayerCharacterData.MoveSpeed;*/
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
}





