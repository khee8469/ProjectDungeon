using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Wall : MonoBehaviour
{
    void RemoveCompulsion(Collider collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            CompulsionMovement compulsion = collider.gameObject.GetComponent<CompulsionMovement>();
            compulsion?.RemoveComponent();
        }
    }
    private void OnCollisionEnter(Collision collision) => RemoveCompulsion(collision.collider);
    private void OnTriggerEnter(Collider collision) => RemoveCompulsion(collision);


}
