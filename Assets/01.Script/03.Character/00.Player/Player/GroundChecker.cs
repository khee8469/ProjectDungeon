using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundChecker : MonoBehaviour
{
    [SerializeField] PlayerController playerController;

    private void OnTriggerEnter(Collider collider)
    {
        if ((1 << collider.gameObject.layer & playerController.GroundMask) != 0)
        {
            //Debug.Log("¶¥");
            playerController.PlayerMove.IsGround = true;
            playerController.PlayerMove.YSpeed = 0;
        }
    }

    private void OnTriggerExit(Collider collider)
    {
        if ((1 << collider.gameObject.layer & playerController.GroundMask) != 0)
        {
            //Debug.Log("°øÁß");
            playerController.PlayerMove.IsGround = false;
        }
    }
}
