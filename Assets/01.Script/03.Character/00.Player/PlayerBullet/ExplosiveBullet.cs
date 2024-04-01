using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ExplosiveBullet : Bullet
{
    private PlayerController controller;

    [SerializeField] LayerMask attackLayer;
    Vector3 startPos;


    private void Start()
    {
        Debug.Log(controller.attackSpeed);
        startPos = transform.position;
    }

    private void Update()
    {
        //기본 이동
        transform.Translate(Vector3.forward * controller.attackSpeed * Time.deltaTime);
        Debug.Log(controller.attackSpeed);
        //AttackDistance();
    }

    private void AttackDistance()
    {
        //일정사거리이상가면 발동
        if ((transform.position - startPos).sqrMagnitude > controller.range * controller.range)
        {
            Debug.Log(2);
            Collider[] colliders = new Collider[10];
            int size = Physics.OverlapSphereNonAlloc(transform.position, controller.areaRange, colliders, attackLayer);
            for (int i = 0; i < size; i++)
            {
                Debug.Log(3);
                IDamagable monster = colliders[i].GetComponent<IDamagable>();
                monster.TakeDamage(controller.damage);
            }

            /*//레이케스트 바닥으로 쏴서 그 위치에 폭발생성
            RaycastHit hit;
            Physics.Raycast(transform.position, Vector2.down, out hit, 10f, groundChecker);
            GameObject gameObject = Instantiate(createBullet, hit.point, Quaternion.identity);*/ 
            Destroy(transform.gameObject);
        }
    }

    /*private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }*/

    private void OnTriggerEnter(Collider collider)
    {
        if ((1 << collider.gameObject.layer & attackLayer) != 0)
        {
            Debug.Log(4);
            Collider[] colliders = new Collider[10];
            int size = Physics.OverlapSphereNonAlloc(transform.position, controller.areaRange, colliders, attackLayer);
            for (int i = 0; i < size; i++)
            {
                Debug.Log(5);
                IDamagable monster = colliders[i].GetComponent<IDamagable>();
                monster.TakeDamage(controller.damage);
            }
            Destroy(transform.gameObject);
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