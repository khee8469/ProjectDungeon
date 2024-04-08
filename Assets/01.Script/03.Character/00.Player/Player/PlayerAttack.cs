using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.ProBuilder.MeshOperations;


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
    //
    Vector3 offset;
    //공격범위 제한용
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

    //공격타겟 제한용
    private int curCount;

    //스킬쿨타임 확인용
    private float lastSkill_1;
    private float lastSkill_2;

    //스킬연속기용
    private bool isCombo;
    private int comboChain;
    private float comboTime;



    private void Start()
    {
        controller = GetComponent<PlayerController>();
        //미러 위치 조정
        offset = new Vector3(0, 1.5f, 0);
        //디멘션 공격범위
        cosRange = Mathf.Cos(20 * Mathf.Deg2Rad);
        //스킬쿨타임
        StartCoroutine(Skill_1CoolTime());
        StartCoroutine(Skill_2CoolTime());
    }

    private void Update()
    {
        Debug.Log($"controller.skill_1CurStack : {controller.skill_1CurStack}");
    }

    private void OnAttack(InputValue value)
    {
        if (!isAttacking && !controller.PlayerMove.IsRolling && !isSkill_1Casting && !isSkill_2Casting)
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
        //미러용
        if (transform.gameObject.name == "Mirror")
        {
            GameObject gameObject = Instantiate(normalAttack, bulletStartPos.position, bulletStartPos.rotation);
        }

        //디멘션용
        if (transform.gameObject.name == "Dimension")
        {
            Collider[] colliders = new Collider[10];
            int size = Physics.OverlapSphereNonAlloc(transform.position, controller.normalRange, colliders, monsterLayer);

            //적이 있을때
            if (size > 0)
            {
                for (int i = 0; i < size; i++)
                {
                    //하나만 공격하기 위한 장치
                    if (curCount < 1)
                    {
                        //몬스터 방향 확인용
                        Transform monster = colliders[i].GetComponent<Transform>();
                        //내적으로 각도확인 적이 있을때
                        if (Vector3.Dot(bulletStartPos.forward, (monster.position - bulletStartPos.position).normalized) > cosRange)
                        {
                            GameObject gameObject = Instantiate(normalAttack, monster.position, monster.rotation);
                            //디멘션스택 ++
                            if (controller.dimensionCurStack < controller.dimensionMaxStack)
                            {
                                controller.dimensionCurStack++;
                            }
                            //디멘션스택 최대면 쿨감
                            else if (controller.dimensionCurStack > controller.dimensionMaxStack)
                            {
                                lastSkill_1 -= 0.1f;
                                lastSkill_2 -= 0.1f;
                            }

                            //한번공격햇으면 종료
                            curCount++;
                            if (curCount >= 1)
                            {
                                break;
                            }
                        }
                    }
                }
                //size가 0이 아니지만 공겨범위내에 없어서 공격을 못했을 경우
                if (curCount == 0)
                {
                    //바닥이면 바닥에 폭발
                    RaycastHit hit;
                    if (Physics.Raycast(bulletStartPos.transform.position, bulletStartPos.transform.forward, out hit, controller.normalRange, groundLayer))
                    {
                        GameObject gameObject = Instantiate(normalAttack, hit.point, Quaternion.identity);
                    }
                    //공중이면 공중에 폭발
                    else if (!Physics.Raycast(bulletStartPos.transform.position, bulletStartPos.transform.forward, out hit, controller.normalRange, groundLayer))
                    {
                        GameObject gameObject = Instantiate(normalAttack, bulletStartPos.transform.position + bulletStartPos.transform.forward * controller.normalRange, bulletStartPos.transform.rotation);
                    }
                }
                curCount = 0;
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
                else if (!Physics.Raycast(bulletStartPos.transform.position, bulletStartPos.transform.forward, out hit, controller.normalRange, groundLayer))
                {
                    GameObject gameObject = Instantiate(normalAttack, bulletStartPos.transform.position + bulletStartPos.transform.forward * controller.normalRange, bulletStartPos.transform.rotation);
                }
            }
        }
    }

    Coroutine attackingCoroutine;
    private void OnSkill_1(InputValue inputValue)
    {
        //EditorApplication.isPaused = true;
        //Debug.Log($"combo : {isCombo}");
        if (controller.skill_1CurStack != 0 && isCombo == false)
        {
            //상태변환용
            if (!isAttacking && !controller.PlayerMove.IsRolling && !isSkill_1Casting && !isSkill_2Casting)
            {
                //미러는 바로 스택 감소, 디멘션은 콤보스킬 코르틴 종료시 감소
                if (transform.gameObject.name == "Mirror")
                {
                    controller.skill_1CurStack--;
                }
                
                if (attackingCoroutine != null)
                    StopCoroutine(attackingCoroutine);
                attackingCoroutine = StartCoroutine(Skill_1Casting());

                //크리확인
                int criInput = Random.Range(1, 101);
                if (criInput <= controller.critical)
                    criticalCheck = true;
                else
                    criticalCheck = false;

                Skill_1();
            }
        }
    }

    Coroutine comboCoroutine;
    private void Skill_1()
    {
        if (transform.gameObject.name == "Mirror")
        {
            GameObject gameObject = Instantiate(skill_1, bulletStartPos.position, bulletStartPos.rotation);
        }

        if (transform.gameObject.name == "Dimension")
        {
            if (comboCoroutine != null)
            {
                StopCoroutine(comboCoroutine);
            }

            //콤보 1
            if (comboChain == 0)
            {
                comboCoroutine = StartCoroutine(Skill_1Combo()); //3초동안 콤보상태
                //바닥에서만 실행
                RaycastHit hit;
                bool raycastHit = Physics.Raycast(bulletStartPos.transform.position,
                    bulletStartPos.transform.forward, out hit, controller.skill_1Range, groundLayer);

                //바닥이 아닌 최대사거리 위치 저장
                Vector3 spawnPoint = bulletStartPos.transform.position + bulletStartPos.transform.forward * controller.skill_1Range;

                //바닥에 쐇을때
                if (raycastHit)
                {
                    GameObject gameObject = Instantiate(skill_1, hit.point, Quaternion.identity);
                }
                //공중에 쐇을때 그 아래 바닥에 생성
                else
                {
                    RaycastHit groundHit;
                    Physics.Raycast(spawnPoint, Vector3.down, out groundHit, controller.skill_1Range, groundLayer);

                    GameObject gameobject = Instantiate(skill_1, groundHit.point, Quaternion.identity);
                }
                comboChain = 1;
            }

            /*IEnumerator Skill_1Combo()
            {
                isCombo = true;
                while (comboTime < 3)
                {
                    comboTime += 0.1f;
                    yield return new WaitForSeconds(0.1f);
                    if (comboTime > controller.skill_1PreDelay)
                    {
                        //다음 콤보 가능
                        isCombo = false;
                    }
                }
                //스킬 사용 종료
                //Debug.Log(7777777);
                comboTime = 0;
                controller.skill_1CurStack--;
                comboChain = 0;
            }*/

            //콤보 2
            else if (comboChain == 1 && isCombo == false)
            {
                comboCoroutine = StartCoroutine(Skill_1Combo()); //3초동안 콤보상태

                if(controller.dimensionCurStack == 0)
                {
                    //콤보종료
                    controller.skill_1CurStack--;
                    comboChain = 0;
                    comboTime = 0;
                }
                else if(controller.dimensionCurStack == 1)
                {
                    //하나생성
                    skill_1.GetComponent<DimensionSkill_1Bullet>().Combo2();
                }
                else if (controller.dimensionCurStack == 2)
                {
                    //두개생성
                    skill_1.GetComponent<DimensionSkill_1Bullet>().Combo2();
                }
                else if (controller.dimensionCurStack >= 3)
                {
                    //세개생성
                    skill_1.GetComponent<DimensionSkill_1Bullet>().Combo2();
                }


                comboChain = 2;
            }
            //콤보 3
            else if (comboChain == 2 && isCombo == false)
            {
                if(controller.dimensionCurStack < 4)
                {
                    //콤보종료
                    controller.skill_1CurStack--;
                    comboChain = 0;
                    comboTime = 0;
                }
                else if(controller.dimensionCurStack == 4)
                {
                    //마지막 생성
                    skill_1.GetComponent<DimensionSkill_1Bullet>().Combo3();

                    controller.skill_1CurStack--;
                    comboChain = 0;
                    comboTime = 0;
                }
            }
        }
    }

    private void OnSkill_2()
    {
        if (controller.skill_2CurStack != 0)
        {
            //상태변환용
            if (!isAttacking && !controller.PlayerMove.IsRolling && !isSkill_1Casting && !isSkill_2Casting)
            {
                controller.skill_2CurStack--;
                //크리확인
                int criInput = Random.Range(1, 101);
                if (criInput <= controller.critical)
                    criticalCheck = true;
                else
                    criticalCheck = false;

                StartCoroutine(Skill_2Casting());
            }
        }
    }

    private void Skill_2()
    {
        if (transform.gameObject.name == "Mirror")
        {
            //생성 이펙트 필요한가
            GameObject gameObject3 = Instantiate(skill_2, ultBulletStartPos.position, ultBulletStartPos.rotation);
        }

        if (transform.gameObject.name == "Dimension")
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
        yield return new WaitForSeconds(controller.skill_1PreDelay);
        isSkill_1Casting = false;
    }

    //스킬1 스택관리용
    IEnumerator Skill_1CoolTime()
    {
        lastSkill_1 = Time.time;
        while (true)
        {
            //스택이 최대가 아닐때
            if (controller.skill_1CurStack < controller.skill_1MaxStack)
            {
                if (lastSkill_1 + controller.skill_1CoolTime < Time.time)
                {
                    controller.skill_1CurStack++;
                    lastSkill_1 = Time.time;
                }
            }
            else
            {
                lastSkill_1 = Time.time;
            }
            yield return new WaitForSeconds(0.1f);
        }
    }

    IEnumerator Skill_1Combo()
    {
        isCombo = true;
        while (comboTime < 3)
        {
            comboTime += 0.1f;
            yield return new WaitForSeconds(0.1f);
            if (comboTime > controller.skill_1PreDelay)
            {
                //다음 콤보 가능
                isCombo = false;
            }
        }
        //스킬 사용 종료
        //Debug.Log(7777777);
        comboTime = 0;
        controller.skill_1CurStack--;
        comboChain = 0;
    }

    IEnumerator Skill_2Casting()
    {
        isSkill_2Casting = true;
        controller.Animator.SetBool("Skill_2Delay", true);
        yield return new WaitForSeconds(controller.skill_2PreDelay / 2);
        controller.Animator.SetBool("Skill_2Delay", false);
        Skill_2();
        yield return new WaitForSeconds(controller.skill_2PreDelay / 2);
        isSkill_2Casting = false;
    }

    IEnumerator Skill_2CoolTime()
    {
        lastSkill_2 = Time.time;
        while (true)
        {
            //스택이 최대가 아닐때
            if (controller.skill_2CurStack < controller.skill_2MaxStack)
            {
                if (lastSkill_2 + controller.skill_2CoolTime < Time.time)
                {
                    controller.skill_2CurStack++;
                    lastSkill_2 = Time.time;
                }
            }
            else
            {
                lastSkill_2 = Time.time;
            }
            yield return new WaitForSeconds(0.1f);
        }
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(bulletStartPos.transform.position, bulletStartPos.transform.position + bulletStartPos.transform.forward * controller.skill_1Range);
    }
}
