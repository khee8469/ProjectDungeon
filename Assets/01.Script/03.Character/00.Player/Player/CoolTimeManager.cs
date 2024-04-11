using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class CoolTimeManager : MonoBehaviour
{
    //비활성화된 오브젝트의 코르틴을 불러와 실행시켜준다.
    public void SaveCoolTimeRoutine(IEnumerator coolTime)
    {
        StartCoroutine(coolTime);
    }
    /*private static CoolTimeManager coolTime;
    public static CoolTimeManager CoolTime {  get { return coolTime; } }


    [SerializeField] PlayerController controller;

    //스킬쿨타임 확인용
    public float mirrorSkill_1Time;
    public float mirrorSkill_2Time;
    public float dimensionSkill_1Time;
    public float dimensionSkill_2Time;

    [Header("1")]
    [SerializeField] public int mirrorSkill_1Stack;
    [SerializeField] public int mirrorSkill_1MaxStack;
    [SerializeField] public int mirrorSkill_1CoolTime;
    [Header("2")]
    [SerializeField] public int mirrorSkill_2Stack;
    [SerializeField] public int mirrorSkill_2MaxStack;
    [SerializeField] public int mirrorSkill_2CoolTime;
    [Header("1")]
    [SerializeField] public int dimensionSkill_1Stack;
    [SerializeField] public int dimensionSkill_1MaxStack;
    [SerializeField] public int dimensionSkill_1CoolTime;
    [Header("2")]
    [SerializeField] public int dimensionSkill_2Stack;
    [SerializeField] public int dimensionSkill_2MaxStack;
    [SerializeField] public int dimensionSkill_2CoolTime;



    private void Awake()
    {
        if (coolTime == null)
        {
            coolTime = this;
        }
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();

        StartCoroutine(MSkill_1CoolTime());
        StartCoroutine(MSkill_2CoolTime());
        StartCoroutine(DSkill_1CoolTime());
        StartCoroutine(DSkill_2CoolTime());
    }



    //스킬1 스택관리용
    IEnumerator MSkill_1CoolTime()
    {
        mirrorSkill_1Time = Time.time;
        while (true)
        {
            //스택이 최대가 아닐때
            if (mirrorSkill_1Stack < mirrorSkill_1MaxStack)
            {
                if (mirrorSkill_1Time + mirrorSkill_1CoolTime < Time.time)
                {
                    mirrorSkill_1Stack++;
                    Debug.Log($"mirrorSkill_1Stack : {mirrorSkill_1Stack}");
                    mirrorSkill_1Time = Time.time;
                }
            }
            else
            {
                mirrorSkill_1Time = Time.time;
            }
            yield return new WaitForSeconds(0.1f);
        }
    }

    IEnumerator MSkill_2CoolTime()
    {
        mirrorSkill_2Time = Time.time;
        while (true)
        {
            //스택이 최대가 아닐때
            if (mirrorSkill_2Stack < mirrorSkill_2MaxStack)
            {
                if (mirrorSkill_2Time + mirrorSkill_2CoolTime < Time.time)
                {
                    mirrorSkill_2Stack++;
                    Debug.Log($"mirrorSkill_2Stack : {mirrorSkill_2Stack}");
                    mirrorSkill_2Time = Time.time;
                }
            }
            else
            {
                mirrorSkill_2Time = Time.time;
            }
            yield return new WaitForSeconds(0.1f);
        }
    }





    //스킬1 스택관리용
    IEnumerator DSkill_1CoolTime()
    {
        dimensionSkill_1Time = Time.time;
        while (true)
        {
            //스택이 최대가 아닐때
            if (dimensionSkill_1Stack < dimensionSkill_1MaxStack)
            {
                if (dimensionSkill_1Time + dimensionSkill_1CoolTime < Time.time)
                {
                    dimensionSkill_1Stack++;
                    Debug.Log($"dimensionSkill_1Stack : {dimensionSkill_1Stack}");
                    dimensionSkill_1Time = Time.time;
                }
            }
            else
            {
                dimensionSkill_1Time = Time.time;
            }
            yield return new WaitForSeconds(0.1f);
        }
    }

    IEnumerator DSkill_2CoolTime()
    {
        dimensionSkill_2Time = Time.time;
        while (true)
        {
            //스택이 최대가 아닐때
            if (dimensionSkill_2Stack < dimensionSkill_2MaxStack)
            {
                if (dimensionSkill_2Time + dimensionSkill_2CoolTime < Time.time)
                {
                    dimensionSkill_2Stack++;
                    Debug.Log($"dimensionSkill_2Stack : {dimensionSkill_2Stack}");
                    dimensionSkill_2Time = Time.time;
                }
            }
            else
            {
                dimensionSkill_2Time = Time.time;
            }
            yield return new WaitForSeconds(0.1f);
        }
    }*/
}
