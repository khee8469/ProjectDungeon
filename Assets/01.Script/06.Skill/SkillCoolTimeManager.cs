using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillCoolTimeManager : MonoBehaviour
{
    IEnumerator coolTimeASkill;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void SaveCoolTimeRoutine(IEnumerator coolTime)
    {
        coolTimeASkill = coolTime;
        StartCoroutine(coolTime);
    }
}
