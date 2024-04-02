using ExitGames.Client.Photon;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AttackerExplosiveBullet : Bullet
{
    [SerializeField] PlayerController controller;

    [SerializeField] LayerMask attackLayer;
    //Vector3 startPos;


    private void Start()
    {
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        //startPos = transform.position;
        Destroy(transform.gameObject, 1f);
    }
    private void Update()
    {
        //기본 이동
        //transform.Translate(Vector3.forward * controller.projectileSpeedSkill_1 * Time.deltaTime);

        //AttackDistance();
    }

    /*private void AttackDistance()
    {
        //일정사거리이상가면 발동
        if ((transform.position - startPos).sqrMagnitude > controller.range * controller.range)
        {
            Collider[] colliders = new Collider[10];
            int size = Physics.OverlapSphereNonAlloc(transform.position, controller.areaRange, colliders, attackLayer);
            for (int i = 0; i < size; i++)
            {
                IDamagable monster = colliders[i].GetComponent<IDamagable>();
                if (monster != null)
                    monster.TakeDamage(controller.damage);
            }

            *//*//레이케스트 바닥으로 쏴서 그 위치에 폭발생성
            RaycastHit hit;
            Physics.Raycast(transform.position, Vector2.down, out hit, 10f, groundChecker);
            GameObject gameObject = Instantiate(createBullet, hit.point, Quaternion.identity);*//* 
        }
    }*/

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, controller.areaRange);
    }

    private void OnTriggerEnter(Collider collider)
    {
        if ((1 << collider.gameObject.layer & attackLayer) != 0)
        {
            Collider[] colliders = new Collider[10];
            int size = Physics.OverlapSphereNonAlloc(transform.position, controller.areaRange, colliders, attackLayer);
            for (int i = 0; i < size; i++)
            {
                IDamagable monster = colliders[i].GetComponent<IDamagable>();
                if(monster != null)
                    monster.TakeDamage(controller.damage);
            }
        }
    }

    //충돌한지점에 장판생성
    /*private void OnTriggerEnter(Collider collider)
    {
        if ((1 << collider.gameObject.layer & groundChecker) != 0)
        {
            GameObject gameObject = Instantiate(createBullet, collider.ClosestPoint(transform.position), transform.rotation);
            Destroy(transform.gameObject);
            //Destroy(gameObject, 3f); // 스킬마다 다르게 
        }
    }*/
}