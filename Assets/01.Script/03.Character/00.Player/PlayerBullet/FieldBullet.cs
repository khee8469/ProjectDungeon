using System.Collections;
using UnityEngine;

public class FieldBullet : Bullet
{
    [SerializeField] LayerMask mask;
    [SerializeField] int damage = 5;

    private void OnTriggerEnter(Collider collider)
    {
        if ((1 << collider.gameObject.layer & mask) != 0)
        {
            IDamagable bullet = collider.GetComponent<IDamagable>();

            StartCoroutine(DotDamage(bullet));
        }
    }

    IEnumerator DotDamage(IDamagable bullet)
    {
        while (bullet != null)
        {
            bullet.TakeDamage(damage,0);
            yield return new WaitForSeconds(0.5f);
        }
    }
}
