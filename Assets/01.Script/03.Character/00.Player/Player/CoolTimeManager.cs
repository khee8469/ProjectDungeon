using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class CoolTimeManager : MonoBehaviour
{
    [SerializeField] PlayerController controller;
    private float charChangeCoolTime;
    public float CharChangeCoolTime { get { return charChangeCoolTime; }
                           set { charChangeCoolTime = value; Debug.Log(1); } }

    private float curChangeTime;
    public float CurChangeTime { get { return curChangeTime; } set { curChangeTime = value; } }
    public bool charChageOn;

    private float charRollingCoolTime;
    public float CharRollingCoolTime { get { return charRollingCoolTime; } 
                            /*set { charRollingCoolTime = value; } */}
    public float curRollingTime;
    public bool charRollingOn;

    //비활성화된 오브젝트의 코르틴을 불러와 실행시켜준다.
    public void SaveCoolTimeRoutine(IEnumerator coolTime)
    {
        StartCoroutine(coolTime);
    }

    private void Awake()
    {

    }

    private void Start()
    {
        controller = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        charChangeCoolTime = 5;
        charRollingCoolTime = 5;
        StartCoroutine(CharChangeTime());
        StartCoroutine(CharRollingTime());
    }

    IEnumerator CharChangeTime()
    {
        CurChangeTime = charChangeCoolTime;
        while (true)
        {
            //스택이 최대가 아닐때
            if (!charChageOn)
            {
                controller.UIData.CharChangeCoolImg.gameObject.SetActive(true);
                if (CurChangeTime > 0)
                {
                    CurChangeTime -= 0.1f;
                }
                else if (CurChangeTime <= 0)
                {
                    charChageOn = true;
                    CurChangeTime = charChangeCoolTime;
                }
            }
            else if (charChageOn)
            {
                if (gameObject.activeSelf)
                {
                    controller.UIData.CharChangeCoolImg.gameObject.SetActive(false);
                }

            }
            yield return new WaitForSeconds(0.1f);
        }
    }

    IEnumerator CharRollingTime()
    {
        curRollingTime = charRollingCoolTime;

        while (true)
        {
            //스택이 최대가 아닐때
            if (!charRollingOn)
            {
                controller.UIData.SpaceCoolImg.gameObject.SetActive(true);
                if (curRollingTime > 0)
                {
                    curRollingTime -= 0.1f;
                }
                else if (curRollingTime <= 0)
                {
                    charRollingOn = true;
                    curRollingTime = charRollingCoolTime;
                }
            }
            else if (charRollingOn)
            {
                if (gameObject.activeSelf)
                {
                    controller.UIData.SpaceCoolImg.gameObject.SetActive(false);
                }
            }
            yield return new WaitForSeconds(0.1f);
        }
    }
    /*{
        //charRollingTime = Time.time;

        while (true)
        {
            yield return new WaitForSeconds(0.1f);
            if (charRollingTime + 8 < Time.time)
            {
                charRollingOn = true;
            }
        }
    }*/
}
