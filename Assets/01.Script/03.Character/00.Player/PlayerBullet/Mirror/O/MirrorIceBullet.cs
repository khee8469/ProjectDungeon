using System;
using UnityEngine;

public class MirrorIceBullet : Bullet
{
    [SerializeField] PlayerController controller;

    [SerializeField] LayerMask attackLayer;

    [SerializeField] GameObject hitEffect;
    [SerializeField] GameObject flashEffect;

    Vector3 startPos;

    //public float damage;

    private void Start()
    {
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        startPos = transform.position;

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
        //Debug.Log(damage);
        //기본 이동
        transform.Translate(Vector3.forward * controller.normalProjectileSpeed * Time.deltaTime);

        AttackDistance();
    }

    private void AttackDistance()
    {
        //일정사거리이상가면 발동
        if ((transform.position - startPos).sqrMagnitude > controller.normalRange * controller.normalRange)
        {
            Collider[] colliders = new Collider[10];
            int size = Physics.OverlapSphereNonAlloc(transform.position, controller.normalAreaRange, colliders, attackLayer);
            for (int i = 0; i < size; i++)
            {
                IDamagable monster = colliders[i].GetComponent<IDamagable>();
                if (monster != null)
                {
                    if(!controller.PlayerAttack.CriticalCheck)
                        monster.TakeDamage((int)(controller.damage * controller.normalDamagePer));
                    else//크리티컬
                        monster.TakeDamage((int)(controller.damage * controller.normalDamagePer * controller.criticalDamage));
                }
                    
            }
            //폭발효과 생성
            GameObject hitInstance = Instantiate(hitEffect, transform.position, gameObject.transform.rotation);
            Destroy(transform.gameObject);
            Destroy(hitInstance, 1f);
            /*//레이케스트 바닥으로 쏴서 그 위치에 폭발생성
            RaycastHit hit;
            Physics.Raycast(transform.position, Vector2.down, out hit, 10f, groundChecker);
            GameObject gameObject = Instantiate(createBullet, hit.point, Quaternion.identity);*/
        }
    }


    private void OnTriggerEnter(Collider collider)
    {
        if (((1 << collider.gameObject.layer) & attackLayer) != 0)
        {
            Collider[] colliders = Physics.OverlapSphere(transform.position, controller.normalAreaRange, attackLayer);
            if (colliders != null)
            {
                for (int i = 0; i < colliders.Length; i++)
                {
                    IDamagable monster = colliders[i].GetComponent<IDamagable>();
                    if (monster != null)
                    {
                        if (!controller.PlayerAttack.CriticalCheck)
                            monster.TakeDamage((int)(controller.damage * controller.normalDamagePer));
                        else//크리티컬
                            monster.TakeDamage((int)(controller.damage * controller.normalDamagePer * controller.criticalDamage));
                    }
                }
            }
            //폭발효과 생성
            Vector3 dir = (collider.transform.position - transform.position).normalized;
            GameObject hitInstance = Instantiate(hitEffect, transform.position, Quaternion.LookRotation(dir));
            Destroy(hitInstance, 1f);
            Destroy(transform.gameObject); // 파괴되는 시간설정필요
        }
    }

    /*public void SetDamage(float damage)
    {
        this.damage = damage;
    }*/

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        //Gizmos.DrawLine(transform.position, Vector3.forward);
    }
}
