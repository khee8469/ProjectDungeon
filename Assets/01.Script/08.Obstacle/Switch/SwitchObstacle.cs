using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchObstacle : MonoBehaviour
{
    [field : SerializeField] public bool isOn { get; private set; }
    [SerializeField] GameObject[] oneObjs;
    [SerializeField] GameObject[] twoObjs;

    void OnChange(Collider collider)
    {
        if(collider.CompareTag("Player"))
            isOn = !isOn;
    }
    private void OnTriggerEnter(Collider other) => OnChange(other);
    private void OnTriggerExit(Collider other) => OnChange(other);
}
