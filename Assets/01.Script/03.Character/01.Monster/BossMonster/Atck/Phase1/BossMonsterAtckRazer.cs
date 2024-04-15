using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class BossMonsterAtckRazer : MonsterState
{
    [SerializeField] AudioClip castingClip;
    [SerializeField] AudioClip breathClip;
    [SerializeField] AudioClip hitClip;
    [SerializeField] float razerCastingTime;
    [SerializeField] float repeatAtckTime;
    [SerializeField] float stopTime;
    [SerializeField] float distance;
    [SerializeField] float rotationSpeed;
    [SerializeField] ulong damage;
    Coroutine AtckCo = null;
    [SerializeField] ParticleSystem razerPrefab;
    GameObject razer;
    Vector3 targetStartPos;
    BossMonsterController con;
    Transform mouth;
    public override void Enter()
    {
        Debug.Log("One");
        base.Enter();
        if (con == null)
            SetData();
        StopMoveAgent();
        targetStartPos = controller.target.target.position;
        transform.LookAt(targetStartPos);
        AtckCo = StartCoroutine(AtckRoutine());
        StartCoroutine(StopRoutine());
    }
    void SetData()
    {
        con = controller as BossMonsterController;
        mouth = con.mouth.transform;
        razer = controller.CopyObj(razerPrefab.gameObject);
        razer.transform.SetParent(mouth);
        razer.transform.localPosition = Vector3.zero;
        razer.transform.rotation = (transform.rotation * Quaternion.Euler(-1, 0, 0));
    }
    public override void EnterAnimation()
    {
    }
    public override void Update()
    {
        base.Update();
    }
    public override void Attack()
    {
        base.Attack();

    }
    IEnumerator AtckRoutine()
    {
        animClipName = "RazerStart";
        ChangeAnimation(animClipName);
        ClipOneShot(castingClip);
        while (true)
        {
            if (controller.anim.GetCurrentAnimatorStateInfo(0).IsName(animClipName))
            {
                if (CurrentAnimIsFinish())
                {
                    break;
                }
            }
            yield return null;
        }
        animClipName = "RazerRoop";
        ChangeAnimation(animClipName, 0.1f);


        ClipOneShot(breathClip);
        atckCo = StartCoroutine(AtckRazer());
        razer.gameObject.SetActive(true);
        razer.GetComponent<ParticleSystem>().Play();
        while (true)
        {
            Quaternion targetRotation = Quaternion.LookRotation(controller.target.target.position - transform.position);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed);
            yield return null;
        }
    }
    Coroutine atckCo = null;
    IEnumerator AtckRazer()
    {
        if (con != null)
        {

            while (true)
            {

                if (mouth != null)
                {
                    if (Physics.Raycast(
                        mouth.position +
                         (-mouth.right * controller.transform.localScale.x),
                          -mouth.right,
                         out RaycastHit hit,
                         distance))
                    {
                        IDamagable dam = hit.collider.GetComponent<IDamagable>();
                        if (dam != null)
                        {
                            Debug.Log("АЁАн!");
                            ClipOneShot(hitClip);
                            dam.TakeDamage(damage);
                        }
                    }

                }
                yield return new WaitForSeconds(repeatAtckTime);
            }
        }
    }
    IEnumerator StopRoutine()
    {
        yield return new WaitForSeconds(stopTime);
        if (razer != null)
            razer.gameObject.SetActive(false);
        StopCoroutine(AtckCo);
        StopCoroutine(atckCo);
        animClipName = "RazerEnd";
        ChangeAnimation(animClipName, 0.1f);
        while (true)
        {
            if (controller.anim.GetCurrentAnimatorStateInfo(0).IsName(animClipName))
            {
                if (CurrentAnimIsFinish())
                {
                    isTransition = true;
                    yield break;
                }
            }
            yield return null;
        }
    }

    public override void ChangeState()
    {
        base.ChangeState();

        if (con != null)
        {
            StartCoroutine(con.RazerCoolTime());
        }
        ChangeState(MonsterEnum.BaseState.Chase);
    }

}
