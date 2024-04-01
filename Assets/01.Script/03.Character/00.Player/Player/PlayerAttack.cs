using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerAttack : MonoBehaviour
{
    [SerializeField] PlayerController controller;
    [SerializeField] GameObject explosiveBullet;
    [SerializeField] GameObject mirror_1Lv;

    [SerializeField] Transform bulletStartPos;
    [SerializeField] Transform MirrorPos;

    Vector3 offset;

    //확인용
    private bool isAttacking;
    public bool IsAttacking { get { return isAttacking; } }

    /*private bool bulletTargeting;
    public bool BulletTargeting { set { bulletTargeting = value; } }*/

    private float lastSkill;

    private void Start()
    {
        //미러 위치 조정
        offset = new Vector3(0, 1.5f, 0);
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

        //기본구체
        GameObject gameObject = Instantiate(explosiveBullet, bulletStartPos.position, bulletStartPos.rotation);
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
        if(Time.time > lastSkill + controller.coolTimeSkill_1)
        {
            lastSkill = Time.time;

            GameObject gameObject2 = Instantiate(mirror_1Lv, MirrorPos.position, MirrorPos.rotation);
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
}
