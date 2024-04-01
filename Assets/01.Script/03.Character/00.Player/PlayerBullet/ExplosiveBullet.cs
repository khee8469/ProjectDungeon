using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosiveBullet : Bullet
{
    [SerializeField] LayerMask mask;
    [SerializeField] int damage = 15;
    [SerializeField] float range;

    private void Start()
    {
        Destroy(gameObject, 0.5f);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }

    private void OnTriggerEnter(Collider collider)
    {
        if ((1 << collider.gameObject.layer & mask) != 0)
        {
            IDamagable target = collider.GetComponent<IDamagable>();
            target.TakeDamage(damage);
        }
    }
}
