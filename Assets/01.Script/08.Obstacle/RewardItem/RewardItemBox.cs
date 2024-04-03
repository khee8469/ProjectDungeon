using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardItemBox : MonoBehaviour
{
    [SerializeField] RewardItem rewardItem;
    [SerializeField] int crashCount;
    [SerializeField] LayerMask layer;
    void OnAttack(Collider collider)
    {
        if(1 << collider.gameObject.layer == layer)
        {
            crashCount--;
            if(crashCount <= 0)
            {
                Instantiate(rewardItem,transform.position,Quaternion.identity);
                Destroy(gameObject);
            }
        }
    }

    private void OnCollisionEnter(Collision collision) => OnAttack(collision.collider);
    private void OnTriggerEnter(Collider other) => OnAttack(other);


}
