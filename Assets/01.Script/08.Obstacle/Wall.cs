using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wall : MonoBehaviour
{
    LimitController limitController;
    // Start is called before the first frame update
    void Start()
    {
        if(limitController == null)
            limitController = FindObjectOfType<LimitController>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            limitController.StopLimit();
        }
    }


}
