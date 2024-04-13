using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.InputSystem;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] float mouseSpeed;
    [SerializeField] Transform cameraRoot;
    [SerializeField] Transform bulletStartPos;

    public Vector3 mouseInput;
    public float xRotation;

    private void Awake()
    {
        mouseSpeed = 10;
        cameraRoot = transform.GetChild(0).transform;
        bulletStartPos = transform.GetChild(1).transform;
    }

    private void OnEnable()
    {
        //컨트롤러에서 실행중
        //Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnDisable()
    {
        //Cursor.lockState = CursorLockMode.None;
    }

    private void Update()
    {
        Rotation();
    }


    private void OnRotation(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();

        mouseInput.x = input.x;
        mouseInput.y = input.y;
    }

    private void Rotation()
    {
        //좌우 회전
        transform.Rotate(Vector3.up, mouseInput.x * mouseSpeed * Time.deltaTime);
        //위아래 회전
        xRotation -= mouseInput.y * mouseSpeed * Time.deltaTime;
        xRotation = Mathf.Clamp(xRotation, -30f,30f);
        cameraRoot.localRotation = Quaternion.Euler(xRotation, 0, 0);
        bulletStartPos.localRotation = Quaternion.Euler(xRotation, 0, 0);
    }
}
