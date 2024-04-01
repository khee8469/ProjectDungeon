using Unity.VisualScripting;
using UnityEngine;

public class MirrorBullet : Bullet, IDamagable
{
    //플레이어의 공격감지
    [SerializeField] LayerMask monsterLayer;

    [SerializeField] int hp;
    [SerializeField] int outputRange;


    private void Start()
    {
        Destroy(gameObject,10f);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, outputRange);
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
        int size = Physics.OverlapSphereNonAlloc(transform.position, outputRange, colliders,monsterLayer);
        for (int i = 0; i < size; i++)
        {
            IDamagable monster = colliders[i].GetComponent<IDamagable>();
            monster.TakeDamage(damage/2);
        }
    }
}
