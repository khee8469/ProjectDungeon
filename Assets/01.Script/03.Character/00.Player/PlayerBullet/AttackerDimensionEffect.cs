using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackerDimensionEffect : Bullet
{
    [SerializeField] PlayerController controller;
    [SerializeField] GameObject needle;
    [SerializeField] Transform Middle;
    [SerializeField] Transform Last;
    [SerializeField] LayerMask attackLayer;
    //Vector3 startPos;


    private void Start()
    {
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        //startPos = transform.position;
        Destroy(transform.gameObject, 1f);
    }
    private void Update()
    {
        
    }

    
}
