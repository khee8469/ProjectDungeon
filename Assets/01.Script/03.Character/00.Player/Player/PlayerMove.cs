using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Processors;

public class PlayerMove : MonoBehaviour
{
    PlayerController playerController;
    CharacterController controller;
    public CharacterController Controller { get { return controller; } }

    private Vector3 moveInput;
    public Vector3 MoveInput { get { return moveInput; } }
    private Vector3 inputDirection;
    public Vector3 InputDirection { get { return inputDirection; } }
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpSpeed;
    [SerializeField] private float dashPower;
    public float DashPower {  get { return dashPower; } }

    public bool isRolling;
    private float ySpeed;
    private bool isJumping;
    public bool IsJumping { get { return isJumping; } set { isJumping = value; } }
    public float YSpeed { get { return ySpeed; } }

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {

    }

    private void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();

        moveInput.x = input.x;
        moveInput.z = input.y;
    }

    public void Move()
    {
        //기본 움직임
        controller.Move(transform.forward * moveInput.z * moveSpeed * Time.deltaTime);
        controller.Move(transform.right * moveInput.x * moveSpeed * Time.deltaTime);
    }


    private void OnRolling(InputValue value)
    {
        inputDirection = transform.forward * moveInput.z + transform.right * moveInput.x;
        StartCoroutine(RollingCheck());
    }

    public void Rolling()
    {
        Controller.Move(InputDirection * DashPower * Time.deltaTime);
    }

    //확인용
    IEnumerator RollingCheck()
    {
        isRolling = true;
        yield return new WaitForSeconds(0.5f);
        isRolling = false;
    }

    
    private void OnJump(InputValue value)
    {
        if(!isJumping)
        {
            //점프누른순간 방향
            inputDirection = transform.forward * moveInput.z + transform.right * moveInput.x;
            isJumping = true;
            ySpeed = jumpSpeed;
        }
    }

    public void Jump()
    {
        // 누르고있던 방향으로 점프
        controller.Move((transform.up * ySpeed + inputDirection * moveSpeed) * Time.deltaTime);
        
        //중력
        ySpeed += 3 * Physics.gravity.y * Time.deltaTime;
    }
}
