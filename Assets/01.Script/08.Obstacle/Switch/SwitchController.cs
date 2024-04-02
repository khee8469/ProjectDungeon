using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchController : MonoBehaviour
{
    [SerializeField] GameObject[] layerOneObj;
    [SerializeField] GameObject[] layerTwoObj;

    public int OnLayer { get; private set; }

    public void SetLayer(int layer, bool layerState = false)
    {
        if (layerState)
            OnLayer = layer;
        else
            OnLayer = layer == 1 ? 0 : 1;

        if (layer == 0)
        {
            SetLayerChange(layerOneObj, layerState);
            SetLayerChange(layerTwoObj, !layerState);
        }
        else if (layer != 0)
        {
            SetLayerChange(layerOneObj, !layerState);
            SetLayerChange(layerTwoObj, layerState);
        }
    }
    void SetLayerChange(GameObject[] objs, bool layerState = false)
    {
        if (objs == null)
            return;
        for (int i = 0; i < objs.Length; i++)
            objs[i]?.SetActive(layerState);
    }
}
