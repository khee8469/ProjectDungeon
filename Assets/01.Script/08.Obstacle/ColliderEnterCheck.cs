using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public static class ColliderEnterCheck 
{
    public static bool ColliderCheck(this GameObject collider, float collXLenth, float collZLenth,Vector3 playerPos, float playerRadius)
    {
        Vector3 ownerPos = collider.transform.position;
        Vector3 collLenth = new Vector3(collXLenth, 0, collZLenth);

        if(SideCheck(ownerPos, collLenth, playerPos, playerRadius))
        {
            if(HeightCheck(ownerPos, collLenth, playerPos, playerRadius))
            {
                return true;
            }
        }
        return false;
    }
    static bool SideCheck(Vector3 ownerPos, Vector3 collLenth, Vector3 playerPos, float playerRadius)
    {
        float xLower = ownerPos.x - collLenth.x;
        float xHighter = ownerPos.x + collLenth.x;
        if(
            xLower <= playerPos.x - playerRadius &&
            xHighter >= playerPos.x + playerRadius
            )
        {
            return true;
        }
        return false;
    }

    static bool HeightCheck(Vector3 ownerPos, Vector3 collLenth, Vector3 playerPos, float playerRadius)
    {
        float zLower = ownerPos.z - collLenth.z;
        float zHighter = ownerPos.z + collLenth.z;
        if (
            zLower <= playerPos.z - playerRadius &&
            zHighter >= playerPos.z + playerRadius
            )
        {
            return true;
        }
        return false;
    }


}
