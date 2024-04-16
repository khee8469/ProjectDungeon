using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

[Serializable]
public class BossMonsterAtckRightSwing : MonsterAtckState
{
    [SerializeField] AudioClip swingClip;
    [SerializeField] AudioClip hitClip;
    Transform atckTrans;
    [SerializeField] float radius;
    [SerializeField] ulong damage;
    Collider[] coll;
    void OnSet()
    {
        animClipName = "Attack 2";
        BossMonsterController con = controller.ownerState.controller as BossMonsterController;
        if (con != null)
            atckTrans = con.leftArm;
        coll = new Collider[1];
    }
    public override void StartClip()
    {
        base.StartClip();
        controller.ownerState.ClipOneShot(swingClip);
    }
    public override void Enter()
    {
        base.Enter();
        if (animClipName == null || animClipName == "")
        {
            OnSet();
        }
        Vector3 dir = controller.ownerState.transform.ForwardToTargetDirection(controller.Target);
        if (dir.z < 2.5)
        {
            animClipName = "Attack 3";
            //ChangeAnimation(animClipName);
            controller.ownerState.controller.anim.Play(animClipName, -1, 0);
            controller.ownerState.ClipOneShot(swingClip);
        }
        else
        {
            isTransition = true;
        }
    }
    public override void Attack()
    {
        base.Attack();
        if (Physics.OverlapSphereNonAlloc(atckTrans.position, radius, coll, controller.ownerState.controller.layer) > 0)
        {
            Debug.Log("RightSwing");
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
            controller.EscapeState();
    }
    public override void Exit()
    {
        base.Exit();
    }
}
