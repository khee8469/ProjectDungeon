using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    PlayerController controller;

    CharacterController characterController;
    public CharacterController Controller { get { return characterController; } }

    private Vector3 moveInput;
    public Vector3 MoveInput { get { return moveInput; } set { moveInput = value; } }

    private Vector3 inputDirection;
    public Vector3 InputDirection { get { return inputDirection; } }

    //구르는 방향 저장용
    private float inputZ;
    public float InputZ { get { return inputZ; } }
    //구르는 방향 저장용
    private float inputX;
    public float InputX { get { return inputX; } }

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
            if (ySpeed > 3 * Physics.gravity.y)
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
        //블렌드 애니메이션 입력용
    }

    public void Move()
    {
        //기본 움직임
        if (moveInput.z > 0)
        {
            characterController.Move(transform.forward * moveInput.z * controller.moveSpeed * Time.deltaTime);
        }
        //뒷걸음 느리게
        else if (moveInput.z < 0)
        {
            characterController.Move(transform.forward * moveInput.z * (controller.moveSpeed * 0.5f) * Time.deltaTime);
        }
        //옆걸음
        characterController.Move(transform.right * moveInput.x * controller.moveSpeed * Time.deltaTime);
    }


    private void OnRolling(InputValue value)
    {
        //공격중이지 않을때
        if (!controller.PlayerAttack.IsAttacking && !controller.PlayerAttack.IsSkill_1Casting && !controller.PlayerAttack.IsSkill_2Casting)
        {
            inputZ = moveInput.z;
            inputX = moveInput.x;

            //구를 방향
            inputDirection = transform.forward * moveInput.z + transform.right * moveInput.x;
            StartCoroutine(RollingCheck());
        }
    }

    public void Rolling()
    {
        Controller.Move(InputDirection * (controller.moveSpeed * 2) * Time.deltaTime);
    }

    IEnumerator RollingCheck()
    {
        isRolling = true;
        yield return new WaitForSeconds(0.5f);
        isRolling = false;
    }

    //private void OnTriggerEnter(Collider collider)
    //{
    //    //발판만 확인가능한 레이어가있으면 좋겟다
    //    LimitObstacle game = collider.GetComponent<LimitObstacle>();
    //    if (game != null) 
    //    {
    //        StartCoroutine(Interacting());
    //    }
    //}

    //IEnumerator Interacting()
    //{
    //    controller.Interacting = true;
    //    yield return new WaitForSeconds(3f);
    //    controller.Interacting = false;
    //}
}
