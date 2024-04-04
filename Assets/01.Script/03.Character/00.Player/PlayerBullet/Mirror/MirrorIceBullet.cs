using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MirrorIceBullet : Bullet
{
    [SerializeField] PlayerController controller;

    [SerializeField] LayerMask attackLayer;

    Vector3 startPos;

    private void Start()
    {
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        startPos = transform.position;
    }


}
