using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;


public class PlayerAttack : MonoBehaviour
{
    [SerializeField] PlayerController controller;
    [SerializeField] GameObject normalAttack;
    [SerializeField] GameObject skill_1;
    [SerializeField] GameObject skill_2;
    [SerializeField] Transform bulletStartPos;
    [SerializeField] Transform ultBulletStartPos;

    [SerializeField] LayerMask groundLayer;
    [SerializeField] LayerMask monsterLayer;
    Vector3 offset;
    float cosRange;

    //크티리컬인지 공격이나,스킬사용시 확인후 저장
    private bool criticalCheck;
    public bool CriticalCheck { get { return criticalCheck; } }
    //공격중인지 확인
    private bool isAttacking;
    public bool IsAttacking { get { return isAttacking; } }
    //스킬1사용중인지 확인
    private bool isSkill_1Casting;
    public bool IsSkill_1Casting { get { return isSkill_1Casting; } }
    //스킬2사용중인지 확인
    private bool isSkill_2Casting;
    public bool IsSkill_2Casting { get { return isSkill_2Casting; } }

    //반사된 공격
    /*private bool isReflecting;
    public bool IsReflecting { get { return isReflecting; } }*/

    //스킬쿨타임 확인용
    private float lastSkill_1;
    private float lastSkill_2;

    private float skill_1CoolTime;

    private void Start()
    {
        //미러 위치 조정
        offset = new Vector3(0, 1.5f, 0);
        //딜러용 공격범위
        cosRange = Mathf.Cos(20 * Mathf.Deg2Rad);
        //mirror skill_1 스택
        StartCoroutine(Skill_1CoolTime());
    }

    private void Update()
    {

    }

    private void OnAttack(InputValue value)
    {
        if (!isAttacking && !isSkill_1Casting && !isSkill_2Casting)
        {
            //크리확인
            int criInput = Random.Range(1, 101);
            if (criInput <= controller.critical)
                criticalCheck = true;
            else
                criticalCheck = false;

            Attack();
            //상태변환용
            StartCoroutine(Attacking());
        }
    }

    private void Attack()
    {

        /*// 공격지점에 타겟이있으면
        if (bulletTargeting)
        {
            Vector3 dir2 = (bulletTargetChecker.position - bulletStartPos.position).normalized;
            bulletStartPos.transform.forward = dir2;// 발사 방향 지정
            GameObject gameObject2 = Instantiate(explosiveBullet, bulletStartPos.position, bulletStartPos.rotation);
        }
        // 공격지점에 타겟이없으면
        else if (!bulletTargeting)
        {
            Vector3 dir1 = ((transform.position + offset) - bulletStartPos.position).normalized;
            bulletStartPos.transform.forward = dir1;
            GameObject gameObject1 = Instantiate(explosiveBullet, bulletStartPos.position, bulletStartPos.rotation);
        }*/

        if (transform.gameObject.name == "Mirror")
        {
            //미러용
            GameObject gameObject = Instantiate(normalAttack, bulletStartPos.position, bulletStartPos.rotation);
        }


        if (transform.gameObject.name == "Player_1")
        {
            //딜러용
            Collider[] colliders = new Collider[5];
            int size = Physics.OverlapSphereNonAlloc(transform.position, controller.range, colliders, monsterLayer);
            //Debug.Log(size);
            if (size > 0)
            {
                for (int i = 0; i < size; i++)
                {
                    Transform monster = colliders[i].GetComponent<Transform>();
                    //내적으로 각도확인 적이 있을때
                    if (Vector3.Dot(bulletStartPos.forward, (monster.position - bulletStartPos.position).normalized) > cosRange)
                    {
                        GameObject gameObject = Instantiate(normalAttack, monster.position, monster.rotation);
                        //디멘션스택 ++
                        if (controller.curStack < 4)
                        {
                            controller.curStack++;
                        }
                        //쿨감
                        else if (controller.curStack > 4)
                        {
                            lastSkill_1 += 0.1f;
                            lastSkill_2 += 0.1f;
                        }
                        //Debug.Log(controller.curStack);


                        return;

                    }
                    else // 적이없으면 최대 사거리에 폭발
                    {
                        //바닥이면 바닥에 폭발
                        RaycastHit hit;
                        if (Physics.Raycast(bulletStartPos.transform.position, bulletStartPos.transform.forward, out hit, controller.normalRange, groundLayer))
                        {
                            GameObject gameObject = Instantiate(normalAttack, hit.point, Quaternion.identity);
                        }
                        //공중이면 공중에 폭발
                        else if (!Physics.Raycast(bulletStartPos.transform.position, bulletStartPos.transform.forward, out hit, controller.range, groundLayer))
                        {
                            GameObject gameObject = Instantiate(normalAttack, bulletStartPos.transform.position + bulletStartPos.transform.forward * controller.normalRange, bulletStartPos.transform.rotation);
                        }
                    }
                }
            }

            else // 적이없으면 최대 사거리에 폭발
            {
                //바닥이면 바닥에 폭발
                RaycastHit hit;
                if (Physics.Raycast(bulletStartPos.transform.position, bulletStartPos.transform.forward, out hit, controller.range, groundLayer))
                {
                    GameObject gameObject = Instantiate(normalAttack, hit.point, Quaternion.identity);
                }
                //공중이면 공중에 폭발
                else if (!Physics.Raycast(bulletStartPos.transform.position, bulletStartPos.transform.forward, out hit, controller.range, groundLayer))
                {
                    GameObject gameObject = Instantiate(normalAttack, bulletStartPos.transform.position + bulletStartPos.transform.forward * controller.range, bulletStartPos.transform.rotation);
                }
            }
            //Debug.Log(controller.curStack);
        }
    }

    private void OnSkill_1()
    {
        //상태변환용
        if (!isSkill_1Casting && !isAttacking && !isSkill_2Casting && controller.skill_1CurStack != 0/*&& Time.time > lastSkill_1 + controller.skill_1CoolTime*/)
        {
            controller.skill_1CurStack--;
            lastSkill_1 = Time.time;
            //크리확인
            int criInput = Random.Range(1, 101);
            if (criInput <= controller.critical)
                criticalCheck = true;
            else
                criticalCheck = false;

            StartCoroutine(Skill_1Casting());
            Skill_1();
        }
    }

    private void Skill_1()
    {
        if (transform.gameObject.name == "Mirror")
        {
            GameObject gameObject = Instantiate(skill_1, bulletStartPos.position, bulletStartPos.rotation);
            /*if (bulletTargeting)
            {
                Vector3 dir2 = (bulletTargetChecker.position - bulletStartPos.position).normalized;
                bulletStartPos.transform.forward = dir2; // 발사 방향 지정
                GameObject gameObject2 = Instantiate(fieldBullet, bulletStartPos.position, bulletStartPos.rotation);
            }
            // 공격지점에 타겟이없으면
            else if (!bulletTargeting)
            {
                Vector3 dir1 = ((transform.position + offset) - bulletStartPos.position).normalized;
                bulletStartPos.transform.forward = dir1;
                GameObject gameObject1 = Instantiate(fieldBullet, bulletStartPos.position, bulletStartPos.rotation);
            }*/
        }

        if (transform.gameObject.name == "Player_1")
        {
            //바닥에서만 실행
            RaycastHit hit;
            bool raycastHit = Physics.Raycast(bulletStartPos.transform.position, bulletStartPos.transform.forward, out hit, controller.skill_1Range, groundLayer);

            if (Time.time > lastSkill_1 + controller.skill_1CoolTime && raycastHit)
            {
                lastSkill_1 = Time.time;


                GameObject gameObject = Instantiate(skill_1, hit.point, Quaternion.identity);
            }
        }
    }

    private void OnSkill_2()
    {
        //상태변환용
        if (!isSkill_1Casting && !isAttacking && !isSkill_2Casting && Time.time > lastSkill_2 + controller.skill_2CoolTime)
        {
            lastSkill_2 = Time.time;
            //크리확인
            int criInput = Random.Range(1, 101);
            if (criInput <= controller.critical)
                criticalCheck = true;
            else
                criticalCheck = false;

            StartCoroutine(Skill_2Casting());
        }
    }

    private void Skill_2()
    {
        if (transform.gameObject.name == "Mirror")
        {
            //생성 이펙트 필요한가
            GameObject gameObject3 = Instantiate(skill_2, ultBulletStartPos.position, ultBulletStartPos.rotation);
        }

        if (transform.gameObject.name == "Player_1")
        {

        }
    }

    IEnumerator Attacking()
    {
        isAttacking = true;
        yield return new WaitForSeconds(controller.normalPreDelay);
        isAttacking = false;
    }

    IEnumerator Skill_1Casting()
    {
        isSkill_1Casting = true;
        yield return new WaitForSeconds(controller.skill_1PreDelay); // 스킬마다 딜레이
        isSkill_1Casting = false;
    }

    //스킬1 스택관리용
    IEnumerator Skill_1CoolTime()
    {
        skill_1CoolTime = Time.time;
        while (true)
        {
            //스택이 최대가 아닐때
            if (controller.skill_1CurStack < controller.skill_1MaxStack)
            {
                if (skill_1CoolTime + controller.skill_1CoolTime < Time.time)
                {
                    controller.skill_1CurStack++;
                    skill_1CoolTime = Time.time;
                }
            }
            else
            {
                skill_1CoolTime = Time.time;
            }
            yield return new WaitForSeconds(0.1f);
        }
    }

    IEnumerator Skill_2Casting()
    {
        isSkill_2Casting = true;
        controller.Animator.SetBool("Skill_2Delay", true);
        yield return new WaitForSeconds(controller.skill_2PreDelay / 2); // 스킬마다 딜레이
        controller.Animator.SetBool("Skill_2Delay", false);
        Skill_2();
        yield return new WaitForSeconds(controller.skill_2PreDelay / 2);
        isSkill_2Casting = false;
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(bulletStartPos.transform.position, bulletStartPos.transform.position + bulletStartPos.transform.forward * controller.skill_1Range);
    }
}
