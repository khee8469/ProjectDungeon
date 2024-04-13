using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class MultiBattleRoom : MonoBehaviour
{
    BattleRoom roomController;


    private void Awake()
    {
        roomController = GetComponent<BattleRoom>();
    }

    void Start()
    {
        BattleRoomSensor sensor;
        for (int i = 0; i < transform.childCount; i++)
        {
            sensor = transform.GetChild(i).AddComponent<BattleRoomSensor>();
            sensor.SetMultiBattleRoom(this);
        }
    }
    public void OnSensor(Collider collider)
    {
        roomController.SetOn(collider.transform);
        //Destroy(gameObject,1);
    }
}
