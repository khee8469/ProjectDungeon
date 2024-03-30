using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosiveBullet : Bullet
{
    [SerializeField] LayerMask mask;
    [SerializeField] int damage = 15;

    private void OnTriggerEnter(Collider collider)
    {
        if ((1 << collider.gameObject.layer & mask) != 0)
        {
            IDamagable bullet = collider.GetComponent<IDamagable>();

            bullet.TakeDamage(damage);
        }
    }
}
