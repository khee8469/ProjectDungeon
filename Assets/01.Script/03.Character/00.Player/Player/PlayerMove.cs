using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Processors;
using UnityEngine.InputSystem.XR;

public class PlayerMove : MonoBehaviour
{
    PlayerController controller;

    CharacterController characterController;
    public CharacterController Controller { get { return characterController; } }

    private Vector3 moveInput;
    public Vector3 MoveInput { get { return moveInput; } }
    private Vector3 inputDirection;
    public Vector3 InputDirection { get { return inputDirection; } }

    [SerializeField] private float moveSpeed;

    [SerializeField] private float jumpSpeed;

    [SerializeField] private float dashPower;

    private bool isRolling;
    public bool IsRolling { get { return isRolling; } }
   
    private bool isGround;
    public bool IsGround { get { return isGround; } set { isGround = value; } }

    private float ySpeed;
    public float YSpeed { set { ySpeed = value; } }

    private void Awake()
    {
        controller = GetComponent<PlayerController>();
        characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        //공중일때 중력
        if (!controller.PlayerMove.IsGround && !controller.Interacting)
        {
            if(ySpeed > 3 * Physics.gravity.y)
            {
                ySpeed += 3 * Physics.gravity.y * Time.deltaTime;
            }
            characterController.Move(Vector3.up * ySpeed * Time.deltaTime);
        }
        else
        {
            ySpeed = 0;
        }
        //그라운드 체커에서 ySpeed =0 으로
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
        characterController.Move(transform.forward * moveInput.z * moveSpeed * Time.deltaTime);
        characterController.Move(transform.right * moveInput.x * moveSpeed * Time.deltaTime);
    }


    private void OnRolling(InputValue value)
    {
        inputDirection = transform.forward * moveInput.z + transform.right * moveInput.x;
        StartCoroutine(RollingCheck());
    }

    public void Rolling()
    {
        Controller.Move(InputDirection * dashPower * Time.deltaTime);
    }

    //확인용
    IEnumerator RollingCheck()
    {
        isRolling = true;
        yield return new WaitForSeconds(0.5f);
        isRolling = false;
    }
    /*private void OnJump(InputValue value)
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
    }*/
}
