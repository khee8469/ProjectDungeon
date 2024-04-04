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

    //몬스터 충돌확인용
    Collider[] colliders;

    private void Start()
    {
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        //startPos = transform.position;
        Destroy(transform.gameObject, 1f);

        colliders = new Collider[10];
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, controller.normalAreaRange);
    }

    private void OnTriggerEnter(Collider collider)
    {
        if ((1 << collider.gameObject.layer & attackLayer) != 0)
        {
            int size = Physics.OverlapSphereNonAlloc(transform.position, controller.normalAreaRange, colliders, attackLayer);
            for (int i = 0; i < size; i++)
            {
                IDamagable monster = colliders[i].GetComponent<IDamagable>();
                if(monster != null)
                    monster.TakeDamage((int)controller.damage);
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