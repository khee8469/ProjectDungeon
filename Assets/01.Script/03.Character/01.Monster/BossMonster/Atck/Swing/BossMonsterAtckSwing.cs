using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class BossMonsterAtckSwing : MonsterAtckState
{
    [SerializeField] float leftDistance;
    [SerializeField] float rightDistance;
    [SerializeField] float widthDistance;
    public bool Check()
    {
        Vector3 dir = controller.ownerState.transform.ForwardToTargetDirection(controller.Target);
        if(dir.sqrMagnitude == 0)
            return false;
        if ((dir.x > 0 ? dir.x : dir.x * -1) >= widthDistance)
            return false;
        if(dir.z > 0 )
        {
            if(dir.x < 0 && dir.z < leftDistance)
            {
                ChangeState(MonsterEnum.AttackState.LeftSwing);
                return true;
            }
            else if(dir.x > 0 && dir.z < rightDistance)
            {
                ChangeState(MonsterEnum.AttackState.RightSwing);
                return true;
            }
        }
        return false;
    }

    public override void Transition()
    {
        base.Transition();
        if (Check() == false)
            controller.EscapeState();
    }

    public override void Enter()
        => isTransition = true;
}
