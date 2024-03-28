using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LimitController : MonoBehaviour
{
    Coroutine limitCo = null;
    public void StartLimit(Coroutine coroutine)
    {
        StopLimit();
        limitCo = coroutine;
    }
    public void StopLimit()
    {
        if(limitCo != null)
            StopCoroutine(limitCo); 
    }

}
