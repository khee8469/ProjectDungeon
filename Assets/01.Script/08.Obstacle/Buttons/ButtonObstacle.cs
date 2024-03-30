using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonObstacle : MonoBehaviour
{
    public bool isTrigger { get; private set; }
    GameObject onObj;

    void OnTrigger(Collider collision)
    {

        {
            onObj = collision.gameObject;
            isTrigger = true;
        }
    }
    void OffTrigger(Collider collision)
    {
        if(onObj == collision.gameObject)
        {
            onObj = null;
            isTrigger = false;
        }
    }

    private void OnCollisionEnter(Collision collision) => OnTrigger(collision.collider);
    private void OnTriggerEnter(Collider other) => OnTrigger(other);


    private void OnCollisionExit(Collision collision) => OffTrigger(collision.collider);
    private void OnTriggerExit(Collider other) => OffTrigger(other);
}
