using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchManager : MonoBehaviour
{
    [SerializeField] SwitchObstacle[] obstacles;

    private void Start()
        => obstacles = GetComponentsInChildren<SwitchObstacle>();
    public void ChangeSwitch(bool on)
    {
        for (int i = 0; i < obstacles.Length; i++)
            obstacles[i].ChangeLayer(on);
    }
}
