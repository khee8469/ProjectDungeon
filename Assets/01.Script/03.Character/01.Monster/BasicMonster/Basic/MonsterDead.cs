using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class MonsterDead : MonsterState
{
    public override void Enter()
    {
        base.Enter();
        ChangeAnimation("Death");
        controller.DebugLog("Dead");
        controller.IsDeath = true;
        controller.rigid.constraints |= RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezePositionZ;
        //StopMoveAgent();
        controller.agent.enabled = false;

        controller.battleRoom.Count = controller.battleRoom.Count - 1;
    }
    public override void Update()
    {
        base.Update();  

    }
}
