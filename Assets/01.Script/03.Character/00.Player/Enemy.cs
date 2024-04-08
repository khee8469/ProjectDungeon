using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour, IDamagable
{
    public int maxHealth;
    public int curHealth;

    Rigidbody rightbody;
    BoxCollider boxCollider;

    private void Awake()
    {
        rightbody = GetComponent<Rigidbody>();
        boxCollider = GetComponent<BoxCollider>();
    }

    public void TakeDamage(int damage)
    {
        curHealth -= damage;
        Debug.Log(damage);
        //Debug.Log(curHealth);
    }
}
