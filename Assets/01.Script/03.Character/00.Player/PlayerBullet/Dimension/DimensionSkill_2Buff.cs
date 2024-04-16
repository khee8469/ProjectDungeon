using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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

    private void Start()
    {
        Destroy(gameObject, 10);
    }


    private void OnDrawGizmos()
    {
        //버프범위
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 10);
    }

    private void OnTriggerEnter(Collider collider)
    {
        if(((1<<collider.gameObject.layer) & playerLayer) != 0)
        {
            //버프유지
            controller.Buff_1 = true;
            controller.criticalDamage += 0.5f;
            controller.skill_1CoolTime /= 10;
            //Debug.Log($"buff_1 : {controller.buff_1}");
        }
    }

    private void OnTriggerExit(Collider collider)
    {
        if (((1 << collider.gameObject.layer) & playerLayer) != 0)
        {
            //버프 종료 타임시작
            controller.CoolTimeManager.SaveCoolTimeRoutine(buffStop());
        }
    }

    private void OnDisable()
    {
        if (controller.Buff_1)
        {
            controller.CoolTimeManager.SaveCoolTimeRoutine(buffStop());
        }
    }

    IEnumerator buffStop()
    {
        yield return new WaitForSeconds(buffTime);
        controller.Buff_1 = false;
        controller.criticalDamage -= 0.5f;
        controller.skill_1CoolTime *= 10;
        //Debug.Log($"criticalDamage : {controller.criticalDamage}");
    }
}
