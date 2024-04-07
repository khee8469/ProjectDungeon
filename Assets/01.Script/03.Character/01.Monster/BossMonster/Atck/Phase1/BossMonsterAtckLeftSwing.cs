using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossMonsterAtckLeftSwing : MonsterAtckState
{
    public override void EnterAnimation() 
    {

        ChangeAnimation("Attack 2");
    }
    public override void Transition() 
    { 
    
    }
    public override void Exit() 
    { 
    
    }

}
