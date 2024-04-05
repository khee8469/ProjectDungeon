using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossMonsterHitBox : MonoBehaviour, IDamagable
{
    BossMonsterController controller;
    void OnEnable()
    {
        SphereCollider sphereCollider = GetComponent<SphereCollider>();
        if (sphereCollider != null)
        {
            sphereCollider.isTrigger = true;
        }
    }
    public void TakeDamage(int damage)
        => controller?.TakeDamage(damage);
    public void SetController(BossMonsterController _controller) 
        => controller = _controller;


}
