using UnityEngine;

public class MirrorIceBullet : Bullet
{   
    [SerializeField] PlayerController controller;
    [SerializeField] LayerMask attackLayer;

    [SerializeField] GameObject hitEffect;
    [SerializeField] GameObject flashEffect;

    Vector3 startPos;

    Collider[] colliders = new Collider[10];


    private void Awake()
    {
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        attackLayer = (1 << LayerMask.NameToLayer("Monster")) + (1 << LayerMask.NameToLayer("Ground"));
    }

    private void Start()
    {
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
        //기본 이동
        transform.Translate(Vector3.forward * controller.normalProjectileSpeed * Time.deltaTime);

        AttackDistance();
    }

    private void AttackDistance()
    {
        //일정사거리이상가면 발동
        if ((transform.position - startPos).sqrMagnitude > controller.normalRange * controller.normalRange)
        {
            int size = Physics.OverlapSphereNonAlloc(transform.position, controller.normalAreaRange, colliders, attackLayer);
            for (int i = 0; i < size; i++)
            {
                IDamagable monster = colliders[i].GetComponent<IDamagable>();
                if (monster != null)
                {
                    if (!controller.PlayerAttack.CriticalCheck)
                        monster.TakeDamage((ulong)(controller.damage * controller.normalDamagePer * damageMultiplier), controller.skill_1Strength);
                    else//크리티컬
                        monster.TakeDamage((ulong)(controller.damage * controller.normalDamagePer * controller.criticalDamage * damageMultiplier), controller.skill_1Strength);
                }
            }
            //폭발효과 생성
            GameObject hitInstance = Instantiate(hitEffect, transform.position, gameObject.transform.rotation);
            Destroy(transform.gameObject);
            Destroy(hitInstance, 1f);
        }
    }


    private void OnTriggerEnter(Collider collider)
    {
        if (((1 << collider.gameObject.layer) & attackLayer) != 0)
        {
            int size = Physics.OverlapSphereNonAlloc(transform.position, controller.normalAreaRange, colliders, attackLayer);
            for (int i = 0; i < size; i++)
            {
                IDamagable monster = colliders[i].GetComponent<IDamagable>();
                if (monster != null)
                {
                    if (!controller.PlayerAttack.CriticalCheck)
                        monster.TakeDamage((ulong)(controller.damage * controller.normalDamagePer * damageMultiplier), controller.skill_1Strength);
                    else//크리티컬
                        monster.TakeDamage((ulong)(controller.damage * controller.normalDamagePer * controller.criticalDamage * damageMultiplier), controller.skill_1Strength);
                }
            }
            //폭발효과 생성
            Vector3 dir = (collider.transform.position - transform.position).normalized;
            GameObject hitInstance = Instantiate(hitEffect, transform.position, Quaternion.LookRotation(dir));
            Destroy(transform.gameObject); // 미러가 복제할 시간필요
            Destroy(hitInstance, 1f);
        }
    }

    /*private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 1);
    }*/
}