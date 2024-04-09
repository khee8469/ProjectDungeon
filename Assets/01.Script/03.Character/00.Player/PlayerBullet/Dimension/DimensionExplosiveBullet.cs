using UnityEngine;

public class DimensionExplosiveBullet : Bullet
{
    [SerializeField] PlayerController controller;

    [SerializeField] LayerMask attackLayer;
    //Vector3 startPos;

    //몬스터 충돌확인용
    Collider[] colliders = new Collider[10];

    private void Awake()
    {
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        attackLayer = (1 << LayerMask.NameToLayer("Monster"));
        //startPos = transform.position;
        Destroy(transform.gameObject, 1f);
    }

    private void Start()
    {
        
    }

    private void OnTriggerEnter(Collider collider)
    {
        if ((1 << collider.gameObject.layer & attackLayer) != 0)
        {
            int size = Physics.OverlapSphereNonAlloc(transform.position, controller.normalAreaRange, colliders, attackLayer);
            for (int i = 0; i < size; i++)
            {
                IDamagable monster = colliders[i].GetComponent<IDamagable>();
                if (monster != null)
                    if (!controller.PlayerAttack.CriticalCheck)
                        monster.TakeDamage((int)(controller.damage * controller.normalDamagePer * damageMultiplier), controller.strength);
                    else//크리티컬
                        monster.TakeDamage((int)(controller.damage * controller.normalDamagePer * controller.criticalDamage * damageMultiplier), controller.strength);
            }
        }
    }
    /*private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, controller.normalAreaRange);
    }*/
}
