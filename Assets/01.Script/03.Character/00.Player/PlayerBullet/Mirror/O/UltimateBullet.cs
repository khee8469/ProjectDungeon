using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.HID;

public class UltimateBullet : Bullet
{
    [SerializeField] PlayerController controller;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] LayerMask monsterLayer;

    //생성 효과
    [SerializeField] GameObject flashEffect;
    [SerializeField] GameObject hitEffect;

    //거울프리팹
    [SerializeField] GameObject createBullet;

    //베지에 곡선용 중간지점 끝지점
    [SerializeField] Transform createPos1_1;
    [SerializeField] Transform createPos1_2;
    [SerializeField] Transform createPos2_1;
    [SerializeField] Transform createPos2_2;
    [SerializeField] Transform createPos3_1;
    [SerializeField] Transform createPos3_2;

    //보간용
    float time;


    private void Start()
    {
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        //생성이펙트
        GameObject effect = Instantiate(flashEffect, transform.position, Quaternion.identity);
        Destroy(effect, 1f);
        Destroy(gameObject, controller.skill_2Duration);
    }

    private void Update()
    {
        transform.Translate(Vector3.down * controller.skill_2ProjectileSpeed * Time.deltaTime);
        //AttackDistance();
    }

    Collider[] colliders = new Collider[10];

    private void OnTriggerEnter(Collider collider)
    {
        if (((1 << collider.gameObject.layer) & groundLayer) != 0)
        {
            int size = Physics.OverlapSphereNonAlloc(transform.position, controller.skill_2AreaRange, colliders, monsterLayer);
            for (int i = 0; i < size; i++)
            {
                IDamagable monster = colliders[i].GetComponent<IDamagable>();
                if (monster != null)
                {
                    
                    if (!controller.PlayerAttack.CriticalCheck)
                        monster.TakeDamage((ulong)(controller.damage * controller.skill_2DamagePer), controller.skill_2Strength);
                    else//크리티컬
                        monster.TakeDamage((ulong)(controller.damage * controller.skill_2DamagePer * controller.criticalDamage), controller.skill_2Strength);
                }
            }
                
            //히트 이펙트
            GameObject effect = Instantiate(hitEffect, transform.position, Quaternion.identity);
            Destroy(effect, 1f);

            //시작위치 저장
            Transform startPos = transform;

            //미러 거울 생성 후 베지에 곡선활용
            GameObject gameObject1 = Instantiate(createBullet, transform.position, Quaternion.identity);
            StartCoroutine(ObjectCurves(gameObject1, startPos, createPos1_1, createPos1_2));

            GameObject gameObject2 = Instantiate(createBullet, transform.position, Quaternion.identity);
            StartCoroutine(ObjectCurves(gameObject2, startPos, createPos2_1, createPos2_2));

            GameObject gameObject3 = Instantiate(createBullet, transform.position, Quaternion.identity);
            StartCoroutine(ObjectCurves(gameObject3, startPos, createPos3_1, createPos3_2));

            Destroy(transform.gameObject, 0.2f);
        }
    }


    IEnumerator ObjectCurves(GameObject gameObject, Transform startPos, Transform createPos1, Transform createPos2)
    {
        time = 0f;

        while (true)
        {
            time += 0.1f;
            yield return null;
            Vector3 p4 = Vector3.Lerp(startPos.position, createPos1.position, time);
            Vector3 p5 = Vector3.Lerp(createPos1.position, createPos2.position, time);
            gameObject.transform.position = Vector3.Lerp(p4, p5, time);

            if (time > 1f)
            {
                break;
            }
        }
    }


    /*private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, controller.skill_2Range);
    }*/

}
