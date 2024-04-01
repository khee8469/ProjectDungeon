using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;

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

    [SerializeField] private LayerMask bulletTargetMask;
    public LayerMask BulletTargetMask { get { return bulletTargetMask; } }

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
    }



    private void Start()
    {
        PlayerDatas playerData0 = Manager.Resource.Load<PlayerDatas>(ResourceManager.ResourceType.Data,"Swordman");
        PlayerDatas playerData1 = Manager.Resource.Load<PlayerDatas>(ResourceManager.ResourceType.Data,"Archer");
        PlayerDatas playerData2 = Manager.Resource.Load<PlayerDatas>(ResourceManager.ResourceType.Data,"Magition");
        Manager.Data.GameData.SetPlayerData(playerData0);
        Manager.Data.GameData.SetPlayerData(playerData1);
        Manager.Data.GameData.SetPlayerData(playerData2);

        PlayerDatas usedPlayerCharacterData = Manager.Data.GameData.GetPlayerData(2);

        hp = usedPlayerCharacterData.Hp;


        //hp = Manager.Data.GameData.playerData[0].hp;
        //damage = Manager.Data.GameData.playerData[0].damage;
        //defense = Manager.Data.GameData.playerData[0].defense;
        //critical = Manager.Data.GameData.playerData[0].critical;
        //criticalDamage = Manager.Data.GameData.playerData[0].criticalDamage;
        //moveSpeed = Manager.Data.GameData.playerData[0].moveSpeed;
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
}





