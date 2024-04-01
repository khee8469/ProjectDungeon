using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleRoom : MonoBehaviour
{
    public bool IsClear { get; private set; }
    public bool IsClose { get; private set; }

    // Start is called before the first frame update
    void Start()
    {
        IsClear = false;
        IsClose = false;
    }

       
    private void OnTriggerEnter(Collider other) => OnOperation(other);
    private void OnCollisionEnter(Collision collision) => OnOperation(collision.collider);
    void OnOperation(Collider collider)
    {

    }
}
