using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.HID;

public class NormalBullet : MonoBehaviour { }
/*{
    [SerializeField] float speed;
    [SerializeField] float distance;
    [SerializeField] LayerMask groundChecker;
    [SerializeField] GameObject createBullet;

    Vector3 startPos;

    //데미지 적용하려고
    *//*private PlayerController playerController;
    private float damage;*//*

    private void Start()
    {
        startPos = transform.position;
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
            *//*//레이케스트 바닥으로 쏴서 그 위치에 폭발생성
            RaycastHit hit;
            Physics.Raycast(transform.position, Vector2.down, out hit, 10f, groundChecker);
            GameObject gameObject = Instantiate(createBullet, hit.point, Quaternion.identity);*//*

            GameObject gameObject = Instantiate(createBullet, transform.position, Quaternion.identity);
            Destroy(transform.gameObject);
            //Destroy(gameObject, 3f); // 스킬마다 다르게 
        }
    }

    //충돌한지점에 장판생성
    private void OnTriggerEnter(Collider collider)
    {
        if ((1 << collider.gameObject.layer & groundChecker) != 0)
        {
            GameObject gameObject = Instantiate(createBullet, collider.ClosestPoint(transform.position), transform.rotation);
            Destroy(transform.gameObject);
            //Destroy(gameObject, 3f); // 스킬마다 다르게 
        }
    }

    public void SetPlayer(PlayerController playerController)
    {
        //this.playerController = playerController;
        //this.damage = playerController.damage;
    }
}*/
