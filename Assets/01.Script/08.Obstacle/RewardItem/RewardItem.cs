using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardItem : MonoBehaviour
{
    private void Start()
    {
        GetComponent<Collider>().isTrigger = true;
    }
    void AddItem(Collider collider)
    {
        if(collider.gameObject.CompareTag("Player"))
            Destroy(gameObject);
    }
    private void OnTriggerEnter(Collider other) => AddItem(other);
    private void OnCollisionEnter(Collision collision) => AddItem(collision.collider);
}
