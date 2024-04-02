using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchController : MonoBehaviour
{
    [SerializeField] GameObject[] layerOneObj;
    [SerializeField] GameObject[] layerTwoObj;

    SwitchObstacle switchButton;

    public void Switch(SwitchObstacle @switch)
        => switchButton = @switch;

    public int OnLayer { get; private set; }
    public void SetLayerObj(GameObject[] obs , int idx)
    {
        if (idx == 0)
            layerOneObj = obs;
        else 
            layerTwoObj = obs;
        SetLayer(true);
    }
    public void OnEnableLayer(bool onState) => SetLayer(onState);
    void SetLayer(bool layerState = false)
    {
        if (layerState)
        {
            SetLayerChange(layerOneObj, true);
            SetLayerChange(layerTwoObj, false);
        }
        else
        {
            SetLayerChange(layerOneObj, false);
            SetLayerChange(layerTwoObj, true);
        }
    }
    void SetLayerChange(GameObject[] objs, bool layerState)
    {
        if (objs == null)
            return;
        for (int i = 0; i < objs.Length; i++)
            objs[i]?.SetActive(layerState);
    }
}
