using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class MonsterDead : MonsterState
{
    [SerializeField] AudioClip[] audioClips;
    public override void Enter()
    {
        base.Enter();
        ChangeAnimation("Death");
        controller.DebugLog("Dead");
        controller.rigid.constraints |= RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezePositionZ;
        //StopMoveAgent();
        controller.agent.enabled = false;
        controller.battleRoom.RemoveCount(controller);
        controller.RemoveTime = 2.5f;
        controller.IsDeath = true;
    }
    public override void StartClip()
    {
        base.StartClip();
        ClipOneShot(audioClips[UnityEngine.Random.Range(0, audioClips.Length)]);
    }
    public override void Update()
    {
        base.Update();  

    }
}
