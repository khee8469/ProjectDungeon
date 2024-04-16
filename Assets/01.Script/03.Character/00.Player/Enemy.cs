using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class Enemy : MonoBehaviour, IDamagable
{
    public ulong maxHealth;
    public ulong curHealth;

    Rigidbody rightbody;
    BoxCollider boxCollider;

    private void Awake()
    {
        rightbody = GetComponent<Rigidbody>();
        boxCollider = GetComponent<BoxCollider>();
    }

    private void Update()
    {
        transform.Translate(UnityEngine.Vector3.forward * 0.1f * Time.deltaTime);
    }

    public void TakeDamage(ulong damage, int strength)
    {
        curHealth -= damage;
        //Debug.Log(damage);
        //Debug.Log(curHealth);
    }
}
