using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterEnum
{
    public enum BaseState
    {
        Idle,
        Walk,
        Around,
        Chase,
        Return,
        Atck,
        Hit,
        Stun,
        Die,
        BackWalk,
        PhaseOne,
        PhaseTwo,
        EarthQuake,
        Swing,
        END
    }

    public enum AttackState
    {
        Swing,
        Rush,
        Howling,
        LeftSwing,
        RightSwing,
        Razer,
        EarthQuake,
    }
}
