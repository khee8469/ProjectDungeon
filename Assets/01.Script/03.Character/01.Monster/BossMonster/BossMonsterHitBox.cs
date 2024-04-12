using System.Collections;
using System.Collections.Generic;
using System.Numerics;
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
    public void TakeDamage(ulong damage, int strength)
        => controller?.TakeDamage(damage,strength);
    public void SetController(BossMonsterController _controller) 
        => controller = _controller;
}
