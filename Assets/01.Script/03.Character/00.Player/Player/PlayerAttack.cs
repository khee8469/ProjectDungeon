using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.ProBuilder.MeshOperations;


public class PlayerAttack : MonoBehaviour
{
    [SerializeField] PlayerController controller;
    [SerializeField] GameObject explosiveBullet;
    [SerializeField] GameObject mirror_1Lv;
    [SerializeField] GameObject mirror_3Lv;
    [SerializeField] Transform bulletStartPos;
    [SerializeField] Transform ultBulletStartPos;

    [SerializeField] LayerMask groundLayer;
    [SerializeField] LayerMask monsterLayer;
    Vector3 offset;
    float cosRange;

    //확인용
    private bool isAttacking;
    public bool IsAttacking { get { return isAttacking; } }

    /*private bool bulletTargeting;
    public bool BulletTargeting { set { bulletTargeting = value; } }*/

    private float lastSkill_1;
    private float lastSkill_2;

    private void Start()
    {
        //미러 위치 조정
        offset = new Vector3(0, 1.5f, 0);
        cosRange = Mathf.Cos(30 * Mathf.Deg2Rad);
    }

    private void OnAttack(InputValue value)
    {
        if (!isAttacking)
        {
            Attack();
            StartCoroutine(Attacking());  
        }
    }

    private void Attack()
    {
        /*// 공격지점에 타겟이있으면
        if (bulletTargeting)
        {
            Vector3 dir2 = (bulletTargetChecker.position - bulletStartPos.position).normalized;
            bulletStartPos.transform.forward = dir2;// 발사 방향 지정
            GameObject gameObject2 = Instantiate(explosiveBullet, bulletStartPos.position, bulletStartPos.rotation);
        }
        // 공격지점에 타겟이없으면
        else if (!bulletTargeting)
        {
            Vector3 dir1 = ((transform.position + offset) - bulletStartPos.position).normalized;
            bulletStartPos.transform.forward = dir1;
            GameObject gameObject1 = Instantiate(explosiveBullet, bulletStartPos.position, bulletStartPos.rotation);
        }*/

        //if (player)
        //{
            //기본구체
            GameObject gameObject = Instantiate(explosiveBullet, bulletStartPos.position, bulletStartPos.rotation);
        //}

        //if (player1){}

        /*Collider[] colliders = new Collider[10];
        int size = Physics.OverlapSphereNonAlloc(transform.position, controller.areaRange, colliders, monsterLayer);
        for (int i = 0; i < size; i++)
        {
            Transform monster = colliders[i].GetComponent<Transform>();
            //내적으로 각도확인
            if (Vector3.Dot(transform.forward, (monster.position - transform.position).normalized) > cosRange)
            {
                IDamagable monsterDamage = monster.GetComponent<IDamagable>();
                if (monsterDamage != null)
                    monsterDamage.TakeDamage(controller.damage);
            }
        }*/

        //GameObject gameObject = Instantiate(explosiveBullet, );

    }

    IEnumerator Attacking()
    {
        isAttacking = true;
        yield return new WaitForSeconds(0.5f);
        isAttacking = false;
    }

    //explosiveBullet
    private void OnSkill_1()
    {
        if(Time.time > lastSkill_1 + controller.coolTimeSkill_1)
        {
            lastSkill_1 = Time.time;

            GameObject gameObject = Instantiate(mirror_1Lv, bulletStartPos.position, bulletStartPos.rotation);
            /*if (bulletTargeting)
            {
                Vector3 dir2 = (bulletTargetChecker.position - bulletStartPos.position).normalized;
                bulletStartPos.transform.forward = dir2; // 발사 방향 지정
                GameObject gameObject2 = Instantiate(fieldBullet, bulletStartPos.position, bulletStartPos.rotation);
            }
            // 공격지점에 타겟이없으면
            else if (!bulletTargeting)
            {
                Vector3 dir1 = ((transform.position + offset) - bulletStartPos.position).normalized;
                bulletStartPos.transform.forward = dir1;
                GameObject gameObject1 = Instantiate(fieldBullet, bulletStartPos.position, bulletStartPos.rotation);
            }*/
        }
    }

    private void OnSkill_2()
    {
        if (Time.time > lastSkill_2 + controller.coolTimeSkill_2)
        {
            lastSkill_2 = Time.time;

            RaycastHit hit;
            Physics.Raycast(ultBulletStartPos.position, transform.forward, out hit, 10f, groundLayer);

            GameObject gameObject1 = Instantiate(mirror_3Lv, ultBulletStartPos.position + new Vector3(2, 1, 0), ultBulletStartPos.rotation);
            GameObject gameObject2 = Instantiate(mirror_3Lv, ultBulletStartPos.position + new Vector3(-2, 1, 0), ultBulletStartPos.rotation);
            GameObject gameObject3 = Instantiate(mirror_3Lv, ultBulletStartPos.position, ultBulletStartPos.rotation);
        }
    }
}
