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

    private void Update()
    {
        transform.Translate(Vector3.forward * 0.1f * Time.deltaTime);
    }

    public void TakeDamage(int damage, int strength)
    {
        curHealth -= damage;
        //Debug.Log(damage);
        //Debug.Log(curHealth);
    }
}
