using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public interface IDamagable
{
    public void TakeDamage(ulong damage, int strength = 0);
}