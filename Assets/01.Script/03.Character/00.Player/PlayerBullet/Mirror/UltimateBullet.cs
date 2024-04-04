using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.HID;

public class UltimateBullet : Bullet
{
    [SerializeField] PlayerController controller;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] LayerMask monsterLayer;
    [SerializeField] GameObject createBullet;

    Vector3 startPos;

    private void Start()
    {
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        startPos = transform.position;
        Destroy(gameObject, 10f);
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * controller.skill_2ProjectileSpeed * Time.deltaTime);
        AttackDistance();
    }

    private void AttackDistance()
    {
        //일정사거리이상가면 발동
        if ((transform.position - startPos).sqrMagnitude > controller.skill_2Range * controller.skill_2Range)
        {
            Debug.Log(1);
            Collider[] colliders = new Collider[10];
            int size = Physics.OverlapSphereNonAlloc(transform.position, 5, colliders, monsterLayer);
            for (int i = 0; i < size; i++)
            {
                IDamagable monster = colliders[i].GetComponent<IDamagable>();
                if (monster != null)
                    monster.TakeDamage((int)(controller.damage * controller.skill_2DamagePer));
            }
            RaycastHit hit;
            Physics.Raycast(transform.position, Vector2.down, out hit, 10f, groundLayer);
            GameObject gameObject = Instantiate(createBullet, hit.point, Quaternion.identity);

            Destroy(transform.gameObject);
            //레이케스트 바닥으로 쏴서 그 위치에 폭발생성
            
        }
    }

    private void OnTriggerEnter(Collider collider)
    {
        if ((1 << collider.gameObject.layer & groundLayer) != 0)
        {
            Debug.Log(2);
            Collider[] colliders = new Collider[10];
            int size = Physics.OverlapSphereNonAlloc(transform.position, 5, colliders, monsterLayer);
            for (int i = 0; i < size; i++)
            {
                IDamagable monster = colliders[i].GetComponent<IDamagable>();
                if (monster != null)
                    monster.TakeDamage((int)(controller.damage * controller.skill_2DamagePer));
            }
          
            GameObject gameObject = Instantiate(createBullet, collider.ClosestPoint(transform.position), Quaternion.Euler(0, transform.rotation.y, 0));
            Destroy(transform.gameObject);
        }
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, controller.skill_1Range);
    }

}
