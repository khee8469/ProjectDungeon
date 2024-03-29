using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterController : MonoBehaviour
{
    public MonsterStateMachineBase fsm { get; protected set; }
    CircleCollider2D sensor;
    public Rigidbody rigid { get; protected set; }
    public Collider target { get; protected set; }
    [field: SerializeField] public float moveSpeed { get; private set; }


    protected virtual void Awake()
    {
        fsm = new MonsterStateMachineBase();        
        sensor = gameObject.GetOrAddComponent<CircleCollider2D>();
        rigid = GetComponent<Rigidbody>();
    }

    public void SetSensorRadius(float radius)
    {
        if(sensor != null)
            sensor.radius = radius;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
            target = other;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
            target = null;
    }


}
