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
        controller.IsDeath = true;
        StopMoveAgent();

        controller.battleRoom.Count = controller.battleRoom.Count - 1;
    }
}
