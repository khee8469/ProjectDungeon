using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.HID;

[Serializable]
public class BossMonsterAtckEarthQuake : MonsterState
{
    [SerializeField] AudioClip shockClip;
    [SerializeField] AudioClip crashClip;
    [SerializeField] AudioClip hitClip;
    [SerializeField] float atckLength;
    [SerializeField] float[] atckRad;
    [SerializeField] GameObject crashPrefab;
    [SerializeField] GameObject shockPrefab;
    GameObject shock;
    [SerializeField] ulong stonDamage;
    [SerializeField] ulong shockDamage;
    [SerializeField] float radius;
    [SerializeField] float activeFalseTime;
    GameObject[] crashInstance;
    BossMonsterController con;

    public override void Enter()
    {
        Debug.Log("EarthQuake");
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
        if (con != null)
        {
            StartCoroutine(con.EarthCoolTime());
            for (int i = 0; i < crashInstance.Length; i++)
                crashInstance[i].SetActive(false);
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

        if (controller.Phase > 0)
        {
            if (shock != null)
            {
                ClipOneShot(shockClip);
                shock.SetActive(true);
                shock.GetComponent<ParticleSystem>().Play();
                shock.transform.position = transform.position;
                shock.transform.localScale = Vector3.one * radius;
            }
            if (state == false && Physics.OverlapSphereNonAlloc(transform.position, radius, colliders, controller.layer) > 0)
            {
                ClipOneShot(hitClip);
                colliders[0].GetComponent<IDamagable>().TakeDamage(shockDamage);
                Debug.Log("충격!");
            }
        }
    }
    Collider[] colliders = new Collider[1];

    bool ActiveObject()
    {
        bool isAtck = false;
        ClipOneShot(crashClip);
        Vector3 currentPos = new Vector3(transform.position.x, 0.5f, transform.position.z);
        for (int i = 0; i < crashInstance.Length; i++)
        {
            crashInstance[i].SetActive(true);
            crashInstance[i].transform.position = con.leftArm.transform.position;
            ParticleSystem particle = crashInstance[i].GetComponent<ParticleSystem>();
            particle.Play();

            Quaternion targetRotation = Quaternion.Euler(0, atckRad[i], 0);
            Quaternion currentRotation = transform.rotation;
            crashInstance[i].transform.rotation = currentRotation * targetRotation;

            Renderer render = particle.GetComponent<Renderer>();
            Color color = Color.white;
            Vector3 pos = transform.position + new Vector3(0, 0.5f, 0);
            Debug.DrawRay(pos, crashInstance[i].transform.forward * atckLength, Color.magenta,2);
            int count = 0;
            if (isAtck == false)
            {
               count = Physics.OverlapBoxNonAlloc(
               (transform.position + transform.position + crashInstance[i].transform.forward * atckLength) / 2,
               new Vector3(1, 1, atckLength),
               colliders,
               crashInstance[i].transform.rotation,
               con.layer);

                if (count > 0)
                {
                    Debug.Log("타격!");
                    IDamagable dam = colliders[0].GetComponent<IDamagable>();
                    if (dam != null)
                    {
                        color.a = 0.2f;
                        render.material.color = color;
                        dam.TakeDamage(stonDamage);
                        isAtck = true;
                    }
                }
            }
            if(count == 0)
            {
                render.material.color = color;
            }
        }
        StartCoroutine(SetFalse());
        return isAtck;
    }
    IEnumerator SetFalse()
    {
        yield return new WaitForSeconds(activeFalseTime);
        for (int i = 0; i < crashInstance.Length; i++)
            crashInstance[i].SetActive(false);
        shock.SetActive(false);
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
        if (crashInstance == null && crashPrefab != null)
        {
            crashInstance = new GameObject[atckRad.Length];
            for (int i = 0; i < crashInstance.Length; i++)
            {
                crashInstance[i] = controller.CopyObj(crashPrefab);
                crashInstance[i].SetActive(false);
            }
            shock = controller.CopyObj(shockPrefab);
            shock.SetActive(false);
            con = controller as BossMonsterController;
            if(activeFalseTime <= 0)
            {
                activeFalseTime = 3;
            }
        }
    }
}
