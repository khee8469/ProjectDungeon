using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchSelector : MonoBehaviour
{
    [SerializeField] JumperStool jumper;
    public bool isResetState = true;
    public void ReSetSwitch() => isResetState = true;
    [field: SerializeField] public bool isOn { get; private set; }
    [SerializeField] GameObject[] oneObjs;
    [SerializeField] GameObject[] twoObjs;
    SwitchController controller;
    SwitchManager switchManager;
    private void Awake()
    {
        controller = gameObject.AddComponent<SwitchController>();
        BoxCollider coll = GetComponent<BoxCollider>();
        coll.isTrigger = true;
        isResetState = true;
        isOn = true;
        Vector3 size = coll.size;
        size.y = 3;
        GetComponent<BoxCollider>().size = size;
        controller.SetLayerObj(oneObjs, 0);
        controller.SetLayerObj(twoObjs, 1);
    }

    void Start()
    {
        switchManager = GetComponentInParent<SwitchManager>();
        jumper.SetSwitcher(this);
    }
   
    public void ChangeLayer(bool onState)
    {
        isOn = onState;
        controller.OnEnableLayer(isOn);
    }
    void OnChange(Collider collider)
    {
        if (collider.CompareTag("Player") && isResetState)
        {
            switchManager.ChangeSwitch(!isOn);
            isResetState = false;
        }
    }
    private void OnTriggerEnter(Collider other) => OnChange(other);
    private void OnCollisionEnter(Collision collision) => OnChange(collision.collider);
}
