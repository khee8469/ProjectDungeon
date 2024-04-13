using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundChecker : MonoBehaviour
{
    PlayerController playerController;
    private void Start()
        => playerController = GetComponentInParent<PlayerController>();

    private void OnEnable()
    {
        playerController = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
    }


    private void OnTriggerEnter(Collider collider)
    {
        if (((1 << collider.gameObject.layer) & playerController.GroundMask) != 0)
        {
            //Debug.Log("¶¥");
            if (playerController.PlayerMove == null)
            {
                Start();
            }
            playerController.PlayerMove.IsGround = true;

        }
    }

    private void OnTriggerExit(Collider collider)
    {
        if (((1 << collider.gameObject.layer) & playerController.GroundMask) != 0)
        {
            //Debug.Log("°øÁß");
            playerController.PlayerMove.IsGround = false;
        }
    }
}
