using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossMonsterAtckEarthQuake : MonsterAtckState
{
    [SerializeField] LayerMask layer;
    [SerializeField] float upLength;
    [SerializeField] float ignoreLength;
    [SerializeField] float atckLength;
    [SerializeField] float[] atckRad;
    [SerializeField] GameObject crash;
    [SerializeField] int damage;
    [SerializeField] float radius;
    GameObject[] crashInstance;
    public override void Enter()
    {
        base.Enter();
        InstanceObject();
    }

    public override void EnterAnimation()
    {
        base.EnterAnimation();
        ChangeAnimation("Attack 4");
    }
    public override void Transition()
    {
        base.Transition();
        controller.EscapeState();
        StartCoroutine(routine);
    }
    public override void Exit()
    {
        base.Exit();
    }
    public override void Attack()
    {
        bool state = ActiveObject();
        if(controller.ownerState.controller.Phase > 0)
        {
            PhaseTwoAtck(state);
        }
    }
    Collider[] colliders = new Collider[1];
    void PhaseTwoAtck(bool atcked)
    {
        if(atcked)
        {
            int count = Physics.OverlapSphereNonAlloc(controller.ownerState.transform.position, radius, colliders, layer);
            if (count > 0)
            {
                colliders[0].GetComponent<IDamagable>().TakeDamage(10);
            }
        }

    }
    bool ActiveObject()
    {
        bool isAtck = false;
        for (int i = 0; i < crashInstance.Length; i++)
        {
            Quaternion targetRotation = Quaternion.Euler(0, atckRad[i], 0);
            Quaternion currentRotation = controller.ownerState.transform.rotation;
            Quaternion finalRotation = currentRotation * targetRotation;
            crashInstance[i].transform.rotation = finalRotation;
            crashInstance[i].transform.position = controller.ownerState.transform.position;
            Renderer render = crashInstance[i].GetComponent<ParticleSystem>().GetComponent<Renderer>();
            Color color = Color.white;
            if (Physics.Raycast(
                controller.ownerState.transform.position + 
                (controller.ownerState.transform.forward * ignoreLength) + new Vector3(0, upLength, 0), 
                GetForwardToAngleDirection(atckRad[i]),
                out RaycastHit hit,
                atckLength))
            {
                IDamagable dam = hit.collider.GetComponent<IDamagable>();
                if(dam != null)
                {
                    color.a = 0.2f;
                    render.material.color = color;
                    dam.TakeDamage(damage);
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
        Quaternion currentRotation = controller.ownerState.transform.rotation;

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
                crashInstance[i] = controller.ownerState.controller.CopyObj(crash);
            }
        }
    }
}
