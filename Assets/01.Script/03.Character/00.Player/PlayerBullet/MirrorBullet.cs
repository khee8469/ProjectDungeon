using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MirrorBullet : Bullet
{
    //플레이어의 공격감지
    [SerializeField] LayerMask attack;

    private void Update()
    {
        Effect();
    }

    public override void Effect()
    {
       
        
    }

    private void OnTriggerEnter(Collider collider)
    {
        if((1<<collider.gameObject.layer & attack) != 0)
        {

        }
    }
}
