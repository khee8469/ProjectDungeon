using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    protected float damageMultiplier = 1f; // 기본값 1

    public virtual void Effect()
    {

    }

    //미러에 복사된 공격 배율조정
    public void SetDamageMultiplier(float multiplier)
    {
        damageMultiplier = multiplier;
    }
}
