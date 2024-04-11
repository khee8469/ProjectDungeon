using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class DimensionSkill_2Buff : MonoBehaviour
{
    [SerializeField] PlayerController controller;
    [SerializeField] LayerMask playerLayer;
    [SerializeField] float buffTime;

    // Start is called before the first frame update
    void Awake()
    {
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        playerLayer = (1 << LayerMask.NameToLayer("Player"));
        buffTime = 3;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider collider)
    {
        if(((1<<collider.gameObject.layer) & playerLayer) != 0)
        {
            //버프유지
            controller.Buff_1 = true;
            //Debug.Log($"buff_1 : {controller.buff_1}");
        }

        
    }

    private void OnTriggerExit(Collider collider)
    {
        if (((1 << collider.gameObject.layer) & playerLayer) != 0)
        {
            //버프 종료 타임시작
            StartCoroutine(buffStop());
        }
    }

    IEnumerator buffStop()
    {
        yield return new WaitForSeconds(buffTime);
        controller.Buff_1 = false;
        //Debug.Log($"buff_1 : {controller.buff_1}");
    }
}
