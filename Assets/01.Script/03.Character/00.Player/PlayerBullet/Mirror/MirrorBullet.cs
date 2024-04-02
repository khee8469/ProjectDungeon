using Unity.VisualScripting;
using UnityEngine;

public class MirrorBullet : Bullet, IDamagable
{
    [SerializeField] PlayerController controller;
    //플레이어의 공격감지
    [SerializeField] LayerMask monsterLayer;

    int hp;

    private void Start()
    {
        hp = 3;
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        Destroy(gameObject,10f);
    }

    public void TakeDamage(int damage)
    {
        hp--;
        Debug.Log(hp);

        MultiAttack(damage);
        if (hp == 0)
        {
            Destroy(transform.gameObject);
        }
    }

    Collider[] colliders = new Collider[10];
    private void MultiAttack(int damage)
    {
        int size = Physics.OverlapSphereNonAlloc(transform.position, controller.areaRangeSkill_1, colliders, monsterLayer);
        for (int i = 0; i < size; i++)
        {
            IDamagable monster = colliders[i].GetComponent<IDamagable>();
            if(monster != null)
                monster.TakeDamage(damage/2);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, controller.rangeSkill_1);
    }
}
