using System.Collections;
using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;

public class BattleRoomSensor : MonoBehaviour
{
    MultiBattleRoom battleRoomOwner;
    // Start is called before the first frame update
    void Start()
    {
        BoxCollider box = gameObject.AddComponent<BoxCollider>();
        box.isTrigger = true;
    }
    public void SetMultiBattleRoom(MultiBattleRoom battleRoom)
    {
        if(battleRoom != null)
            battleRoomOwner = battleRoom;
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
            battleRoomOwner.OnSensor(other);
    }

}
