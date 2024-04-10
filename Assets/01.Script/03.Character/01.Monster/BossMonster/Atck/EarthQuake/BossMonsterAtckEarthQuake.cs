using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossMonsterAtckEarthQuake : MonsterState
{
    [SerializeField] LayerMask layer;
    [SerializeField] float upLength;
    [SerializeField] float ignoreLength;
    [SerializeField] float atckLength;
    [SerializeField] float[] atckRad;
    [SerializeField] GameObject crash;
    [SerializeField] int stonDamage;
    [SerializeField] int shockDamage;
    [SerializeField] float radius;
    GameObject[] crashInstance;
    public override void Enter()
    {
        base.Enter();
        InstanceObject();
        StopMoveAgent();
    }

    public override void EnterAnimation()
    {
        base.EnterAnimation();
        animClipName = "Attack 4";
        ChangeAnimation(animClipName);
    }
    public override void ChangeState()
    {
        base.ChangeState();
        BossMonsterController con = controller as BossMonsterController;
        if(con != null)
        {
            StartCoroutine(con.EarthCoolTime());
        }
        ChangeState(MonsterEnum.BaseState.Chase);
    }
    public override void Update()
    {
        base.Update();
        if (controller.anim.GetCurrentAnimatorStateInfo(0).IsName(animClipName))
            if (CurrentAnimIsFinish())
                isTransition = true;
    }

    public override void Attack()
    {
        bool state = ActiveObject();
        if(controller.Phase > 0)
        {
            if (state == false && Physics.OverlapSphereNonAlloc(transform.position, radius, colliders, layer) > 0)
            {
                colliders[0].GetComponent<IDamagable>().TakeDamage(shockDamage);
            }
        }
    }
    Collider[] colliders = new Collider[1];

    bool ActiveObject()
    {
        bool isAtck = false;
        for (int i = 0; i < crashInstance.Length; i++)
        {
            Quaternion targetRotation = Quaternion.Euler(0, atckRad[i], 0);
            Quaternion currentRotation = transform.rotation;
            Quaternion finalRotation = currentRotation * targetRotation;
            crashInstance[i].transform.rotation = finalRotation;
            crashInstance[i].transform.position = transform.position;
            Renderer render = crashInstance[i].GetComponent<ParticleSystem>().GetComponent<Renderer>();
            Color color = Color.white;
            if (Physics.Raycast(
                transform.position + 
                (transform.forward * ignoreLength) + new Vector3(0, upLength, 0), 
                GetForwardToAngleDirection(atckRad[i]),
                out RaycastHit hit,
                atckLength))
            {
                IDamagable dam = hit.collider.GetComponent<IDamagable>();
                if(dam != null)
                {
                    color.a = 0.2f;
                    render.material.color = color;
                    dam.TakeDamage(stonDamage);
                    isAtck = true;
                }
            }
            else
            {
                render.material.color = color;
            }
        }
        return isAtck;
    }
    Vector3 GetForwardToAngleDirection(float angle)
    {
        Quaternion currentRotation = transform.rotation;

        Quaternion rotationQuaternion = Quaternion.Euler(0, angle, 0);

        Quaternion finalRotation = currentRotation * rotationQuaternion;

       return (finalRotation * Vector3.forward).normalized;
    }
    void InstanceObject()
    {
        if (crashInstance == null)
        {
            crashInstance = new GameObject[atckRad.Length];
            for (int i = 0; i < crashInstance.Length; i++)
            {
                crashInstance[i] = controller.CopyObj(crash);
            }
        }
    }
}
