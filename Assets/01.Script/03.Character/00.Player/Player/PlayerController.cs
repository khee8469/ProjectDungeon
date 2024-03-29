using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class PlayerController : MonoBehaviour, IInputLimitable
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



    //임시 안죽게하려고
    public int hp;


    private void Awake()
    {
        stateMachine = new BaseStateMachine<MoveState>();
        animator = GetComponent<Animator>();
        playerMove = GetComponent<PlayerMove>();
        playerAttack = GetComponent<PlayerAttack>();

        hp = 100;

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

    private void Update()
    {
        stateMachine.Update();
    }

    /*private void OnTriggerEnter(Collider collider)
    {
        Debug.Log(1);
        if ((1 << collider.gameObject.layer & groundMask) != 0)
        {
            PlayerMove.IsJumping = false;
        }
    }

    private void OnTriggerExit(Collider collider)
    {
        if ((1 << collider.gameObject.layer & groundMask) != 0)
        {
            PlayerMove.IsJumping = true;
        }
    }*/

    public void InputLimitEnter()
    {
        PlayerMove.enabled = false;
    }

    public void InputLimitCancle()
    {
        PlayerMove.enabled = true;
    }
}





