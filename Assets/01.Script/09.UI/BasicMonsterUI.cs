using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BasicMonsterUI : MonoBehaviour
{
    [SerializeField]Image hpBar;
    [SerializeField] Image back;

    public void SetUIHp(float value)
    {
        if (hpBar != null)
            hpBar.fillAmount = value;
    }

    // Update is called once per frame
    void Update()
    {
        back.transform.forward = Camera.main.transform.forward;
    }
}
