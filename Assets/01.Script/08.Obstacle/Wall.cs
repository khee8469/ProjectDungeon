using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Wall : MonoBehaviour
{

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            CompulsionMovement compulsion = collision.gameObject.GetComponent<CompulsionMovement>();
            if(compulsion != null)
            {
                Destroy(compulsion);
            }
        }
    }


}
