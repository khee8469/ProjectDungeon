using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class SwitchObstacle : MonoBehaviour
{
    [field : SerializeField] public bool isOn { get; private set; }
    [SerializeField] GameObject[] oneObjs;
    [SerializeField] GameObject[] twoObjs;
    SwitchController controller;
    SwitchManager switchManager;
    private void Awake()
    {
        controller = gameObject.AddComponent<SwitchController>();
        BoxCollider coll= GetComponent<BoxCollider>();
        coll.isTrigger = true;
        Vector3 size = coll.size;
        size.y = 3;
        GetComponent<BoxCollider>().size = size;
        controller.Switch(this);
        controller.SetLayerObj(oneObjs, 0);
        controller.SetLayerObj(twoObjs, 1);
        isOn = true;
    }
    private void Start() => switchManager = GetComponentInParent<SwitchManager>();
    public void ChangeLayer(bool onState)
    {
        isOn = onState;
        controller.OnEnableLayer(isOn);
    }
    void OnChange(Collider collider)
    {
        if(collider.CompareTag("Player"))
        {
            LimitControll limit = collider.GetComponent<LimitControll>();
            if(limit != null)
            {
                switchManager.ChangeSwitch(!isOn);
                Destroy(limit);
            }
        }
    }
    private void OnTriggerEnter(Collider other) => OnChange(other);
    private void OnCollisionEnter(Collision collision) => OnChange(collision.collider);
}
