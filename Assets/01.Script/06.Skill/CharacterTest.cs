using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterTest
{
    SkillCoolTimeManager skillCoolTimer;
    float ASkillCoolTime;
    bool isReady;

    IEnumerator CoolTimeStart()
    {
        isReady = false;
        yield return new WaitForSeconds(ASkillCoolTime);
        isReady = true;
    }
    // Start is called before the first frame update
    void Start()
    {
        skillCoolTimer.StartCoroutine(CoolTimeStart());
        skillCoolTimer.SaveCoolTimeRoutine(CoolTimeStart());

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
