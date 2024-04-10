using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class BossMonsterAtckRazer : MonsterState
{
    [SerializeField] float repeatAtckTime;
    [SerializeField] float stopTime;
    [SerializeField] float distance;
    Coroutine AtckCo = null;
    [SerializeField] ParticleSystem razer;
    public override void Enter()
    {
        base.Enter();
        StopMoveAgent();
    }

    public override void EnterAnimation()
    {
        animClipName = "Attack 1";
        ChangeAnimation(animClipName);
    }
    public override void Update()
    {
        base.Update();
        if (controller.anim.GetCurrentAnimatorStateInfo(0).IsName(animClipName))
        {
            if (CurrentAnimIsFinish())
            {
                isTransition = true;
            }
        }
    }
    public override void Attack()
    {
        base.Attack();
        AtckCo = StartCoroutine(AtckRoutine());
        StartCoroutine(StopRoutine());
    }
    IEnumerator AtckRoutine()
    {
        BossMonsterController con = controller as BossMonsterController;
        if(con != null)
        {
            Transform mouse = con.mouse.transform;
            if(mouse != null)
            {
                while (true)
                {
                    if (Physics.Raycast(
                    mouse.position +
                    ((mouse.forward) * controller.transform.localScale.x),
                    controller.target.position - transform.position,
                    out RaycastHit hit,
                    distance))
                    {
                        IDamagable dam = hit.collider.GetComponent<IDamagable>();
                        if (dam != null)
                        {
                            //dam.TakeDamage()
                        }
                    }
                    yield return new WaitForSeconds(repeatAtckTime);    
                }

            }
        }
      
    }
    IEnumerator StopRoutine()
    {
        yield return new WaitForSeconds(stopTime);
        razer.gameObject.SetActive(false);
        StopCoroutine(AtckCo);
        isTransition = true;
    }
    public override void ChangeState()
    {
        base.ChangeState();
        BossMonsterController con = controller as BossMonsterController;
        if (con != null)
        {
            StartCoroutine(con.RazerCoolTime());
        }
        ChangeState(MonsterEnum.BaseState.Chase);
    }

}
