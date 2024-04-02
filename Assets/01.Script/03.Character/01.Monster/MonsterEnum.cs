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
    }

    public enum AttackState
    {
        Swing,
        Rush,
        Howling
    }
}
