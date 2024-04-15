using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossMonsterAtckLeftSwing : MonsterAtckState
{
    [SerializeField] AudioClip swingClip;
    [SerializeField] AudioClip hitClip;
    Transform atckTrans;
    [SerializeField] float radius;
    [SerializeField] ulong damage;
    void OnSet()
    {
        animClipName = "Attack 2";
        BossMonsterController con = controller.ownerState.controller as BossMonsterController;
        if (con != null)
            atckTrans = con.leftArm;
    }
    public override void Enter()
    {
        if(animClipName == null || animClipName == "")
        {
            OnSet();
        }
        base.Enter();
    }
    public override void StartClip()
    {
        base.StartClip();
        controller.ownerState.ClipOneShot(swingClip);
    }
    public override void EnterAnimation() 
    {
        ChangeAnimation(animClipName);

    }
    Collider[] coll = new Collider[1];
    public override void Attack()
    {
        base.Attack();
        if (Physics.OverlapSphereNonAlloc(atckTrans.position, radius, coll, controller.ownerState.controller.layer) > 0)
        {
            Debug.Log("LeftSwing");
            coll[0].GetComponent<IDamagable>()?.TakeDamage(damage);
            controller.ownerState.ClipOneShot(hitClip);
        }
    }
    public override void Update()
    {
        base.Update();
        if (controller.ownerState.controller.anim.GetCurrentAnimatorStateInfo(0).IsName(animClipName))
            if (CurrentAnimIsFinish())
                isTransition = true;
    }
    public override void Transition() 
    {
        if(isTransition)
        ChangeState(MonsterEnum.AttackState.RightSwing);
    }
    public override void Exit()
    {
        base.Exit();
    }

}
