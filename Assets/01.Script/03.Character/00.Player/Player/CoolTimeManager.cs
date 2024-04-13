using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class CoolTimeManager : MonoBehaviour
{
    public float charChangeTime;
    public bool charChageOn;

    public float charRollingTime;
    public bool charRollingOn;

    //비활성화된 오브젝트의 코르틴을 불러와 실행시켜준다.
    public void SaveCoolTimeRoutine(IEnumerator coolTime)
    {
        StartCoroutine(coolTime);
    }

    private void Start()
    {
        StartCoroutine(CharChangeTime());
        StartCoroutine(CharRollingTime());
    }

    IEnumerator CharChangeTime()
    {
        charChangeTime = Time.time;

        while (true)
        {
            yield return new WaitForSeconds(0.1f);
            if (charChangeTime + 12 < Time.time)
            {
                charChageOn = true;
            }
        }
    }

    IEnumerator CharRollingTime()
    {
        //charRollingTime = Time.time;

        while (true)
        {
            yield return new WaitForSeconds(0.1f);
            if (charRollingTime + 8 < Time.time)
            {
                charRollingOn = true;
            }
        }
    }
}
