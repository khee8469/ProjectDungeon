using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossMonsterAtckClass : MonoBehaviour
{
    BossMonsterController controller;
    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponentInParent<BossMonsterController>();
    }
    public void Atck()
    {
        controller.Attack();
    }
}
