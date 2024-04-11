using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.HID;

public class MirrorBall : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float distance;
    [SerializeField] LayerMask groundChecker;
    //효과
    [SerializeField] GameObject hitEffect;
    [SerializeField] GameObject flashEffect;
    //생성될 프리팹
    [SerializeField] GameObject createBullet;

    Vector3 startPos;
    Vector3 offset;



    private void Start()
    {
        speed = 10;
        distance = 10;
        groundChecker = (1 << LayerMask.NameToLayer("Ground"));
        
        startPos = transform.position;
        offset = new Vector3(0, 1, 0);
        //flashEffect 생성
        if (flashEffect != null)
        {
            GameObject flashInstance = Instantiate(flashEffect, transform.position, Quaternion.identity);
            flashInstance.transform.forward = gameObject.transform.forward;
            Destroy(flashInstance, 1f);
        }
    }

    private void Update()
    {
        //기본 이동
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
        
        AttackDistance();
    }

    private void AttackDistance()
    {
        //일정사거리이상가면 없지게하기
        if ((transform.position - startPos).sqrMagnitude > distance * distance)
        {
            //레이케스트 바닥으로 쏴서 그 위치에 생성
            RaycastHit hit;
            Physics.Raycast(transform.position, Vector2.down, out hit, 10f, groundChecker);
            //어브젝트 생성
            GameObject gameObject = Instantiate(createBullet, hit.point + offset, Quaternion.identity);
            //생성이펙트효과
            GameObject hitInstance = Instantiate(hitEffect, hit.point + offset, Quaternion.identity);
            Destroy(transform.gameObject);
            Destroy(hitInstance, 1f);
        }
    }

    //충돌한지점에 장판생성
    private void OnTriggerEnter(Collider collider)
    {
        if (((1 << collider.gameObject.layer) & groundChecker) != 0)
        {
            //오브젝트 생성
            GameObject gameObject = Instantiate(createBullet, collider.ClosestPoint(transform.position) + offset, Quaternion.identity);
            //생성이펙트효과
            GameObject hitInstance = Instantiate(hitEffect, collider.ClosestPoint(transform.position) + offset, Quaternion.identity);
            Destroy(transform.gameObject);
            Destroy(hitInstance, 1f);
        }
    }

    /*public void SetPlayer(PlayerController playerController)
    {
        this.playerController = playerController;
        this.damage = playerController.damage;
    }*/
}
