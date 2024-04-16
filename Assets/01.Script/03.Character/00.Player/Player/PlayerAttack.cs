using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.ProBuilder.MeshOperations;

public enum Skill { Combo0, Combo1, Combo2, }
public class PlayerAttack : MonoBehaviour
{
    [SerializeField] PlayerController controller; //
    [SerializeField] GameObject normalAttack;
    [SerializeField] GameObject skill_1;
    [SerializeField] GameObject skill_2;
    [SerializeField] Transform bulletStartPos;
    [SerializeField] Transform ultBulletStartPos;

    [SerializeField] LayerMask groundLayer; //
    [SerializeField] LayerMask monsterLayer; //
    //
    Vector3 offset; //
    //공격범위 제한용
    float cosRange; //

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
    public float mirrorSkill_1Time;
    public float mirrorSkill_2Time;
    public float dimensionSkill_1Time;
    public float dimensionSkill_2Time;

    //스킬연속기용
    private bool isCombo;
    private int comboChain;
    private float comboTime;

    //디멘션 카운터 몇번때려야 증가하는지
    private int attackCount;
    private int attackCountUp = 3;

    private Skill curSkill;


    private void Awake()
    {
        //normalAttack = Manager.Resource.Load<DimensionExplosiveBullet>(ResourceManager.ResourceType.Data, "Dimension/DimensionBall").gameObject;

        controller = GetComponent<PlayerController>();
        bulletStartPos = transform.GetChild(1).transform;
        ultBulletStartPos = transform.GetChild(2).transform;
        groundLayer = (1 << LayerMask.NameToLayer("Ground"));
        monsterLayer = (1 << LayerMask.NameToLayer("Monster")) + (1 << LayerMask.NameToLayer("Mirror"));

        curSkill = Skill.Combo0;
    }


    private void Start()
    {
        //미러 위치 조정
        offset = new Vector3(0, 1.5f, 0);
        //디멘션 공격범위
        cosRange = Mathf.Cos(20 * Mathf.Deg2Rad);
        //스킬쿨타임
        controller.CoolTimeManager.SaveCoolTimeRoutine(Skill_1CoolTime());
        controller.CoolTimeManager.SaveCoolTimeRoutine(Skill_2CoolTime());
    }

    private void Update()
    {

    }

    private void OnAttack(InputValue value)
    {
        if (!isAttacking && !controller.PlayerMove.IsRolling && !isSkill_1Casting && !isSkill_2Casting)
        {
            //controller.TakeDamage(10000,0);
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
                            if (controller.DimensionCurStack < controller.dimensionMaxStack)
                            {
                                //버프상태면 한번에 상승
                                if (controller.Buff_1)
                                {
                                    attackCount += attackCountUp;
                                }
                                    
                                else attackCount++;
                                if (attackCount == attackCountUp) 
                                {
                                    attackCount = 0;
                                    controller.DimensionCurStack++;
                                    //Debug.Log($"dimensionCurStack : {controller.DimensionCurStack}");
                                }
                            }
                            //디멘션스택 최대면 쿨감
                            else if (controller.DimensionCurStack > controller.dimensionMaxStack)
                            {
                                if (attackCount == attackCountUp)
                                {
                                    attackCount = 0;
                                    dimensionSkill_1Time -= 0.1f;
                                    dimensionSkill_2Time -= 0.1f;
                                }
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

    IEnumerator Skill_1Combo()
    {
        //isCombo = true;
        while (comboTime < 3)
        {
            comboTime += 0.1f;
            yield return new WaitForSeconds(0.1f);
            /*if (comboTime > 1)
            {
                //다음 콤보 가능
                isCombo = false;
            }*/
        }
        //스킬 사용 종료
        comboTime = 0;
        curSkill = Skill.Combo0;
        controller.skill_1CurStack--;
        //디멘션 스킬1 종료 시점
        isSkill_1Casting = false;
    }

    Coroutine attackingCoroutine;
    private void OnSkill_1(InputValue inputValue)
    {
        if(gameObject.name == "Mirror")
        {
            if (controller.skill_1CurStack != 0)
            {
                //상태변환용
                if (!isAttacking && !controller.PlayerMove.IsRolling && !isSkill_1Casting && !isSkill_2Casting)
                {
                    controller.skill_1CurStack--;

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
        if (gameObject.name == "Dimension")
        {
            if (controller.skill_1CurStack != 0)
            {
                if (curSkill == Skill.Combo0 && !isAttacking && !controller.PlayerMove.IsRolling && !isSkill_1Casting && !isSkill_2Casting)
                {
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
                if((curSkill == Skill.Combo1 || curSkill == Skill.Combo2) && !isAttacking && !controller.PlayerMove.IsRolling && !isSkill_1Casting && !isSkill_2Casting)
                {
                    //Debug.Log(1);
                    if (attackingCoroutine != null)
                        StopCoroutine(attackingCoroutine);
                    attackingCoroutine = StartCoroutine(Skill_1Casting());
                    Skill_1();
                }
            }
        }
    }


    GameObject skill_1Bullet;
    Coroutine comboCoroutine;
    private void Skill_1()
    {
        if (transform.gameObject.name == "Mirror")
        {
            GameObject gameObject = Instantiate(skill_1, bulletStartPos.position, bulletStartPos.rotation);
        }

        if (transform.gameObject.name == "Dimension")
        {
            //콤보 1
            if (curSkill == Skill.Combo0)
            {
                comboCoroutine = StartCoroutine(Skill_1Combo()); //콤보상태
                //바닥에서만 실행
                RaycastHit hit;
                bool raycastHit = Physics.Raycast(bulletStartPos.transform.position,
                    bulletStartPos.transform.forward, out hit, controller.skill_1Range, groundLayer);

                //바닥이 아닌 최대사거리 위치 저장
                Vector3 spawnPoint = bulletStartPos.transform.position + bulletStartPos.transform.forward * controller.skill_1Range;

                //바닥에 쐇을때
                if (raycastHit)
                {
                    skill_1Bullet = Instantiate(skill_1, hit.point, transform.rotation);
                }
                //공중에 쐇을때 그 아래 바닥에 생성
                else
                {
                    RaycastHit groundHit;
                    Physics.Raycast(spawnPoint, Vector3.down, out groundHit, controller.skill_1Range, groundLayer);

                    skill_1Bullet = Instantiate(skill_1, groundHit.point, transform.rotation);
                }
                //다음콤보조건 
                //comboChain = 1;
                curSkill = Skill.Combo1;
            }




            //여기부터는 생성된 공격에서 생성
            //콤보 2
            else if (curSkill == Skill.Combo1 && isCombo == false && controller.DimensionCurStack > 0)
            {
                if (comboCoroutine != null)
                {
                    StopCoroutine(comboCoroutine);
                }

                comboCoroutine = StartCoroutine(Skill_1Combo()); //콤보상태


                //생성된 공격에서 다음공격 실행 조건
                skill_1Bullet.GetComponent<DimensionSkill_1Bullet>().OnComboChanged(1);

                controller.DimensionCurStack -= 1;
                controller.DimensionCurStack -= 1;
                controller.DimensionCurStack -= 1;
                curSkill = Skill.Combo2;
            }
            //콤보 3
            else if (curSkill == Skill.Combo2 && isCombo == false && controller.DimensionCurStack == 1)
            {
                Debug.Log(4);
                if (comboCoroutine != null)
                {
                    StopCoroutine(comboCoroutine);
                }

                //마지막 생성
                skill_1Bullet.GetComponent<DimensionSkill_1Bullet>().OnComboChanged(2);
                //디멘션 스킬1 종료 시점
                controller.skill_1CurStack--;
                controller.DimensionCurStack = 0;
                curSkill = Skill.Combo0;
                comboTime = 0;
                isSkill_1Casting = false;
            }
        }
    }

    private void OnSkill_2()
    {
        if(gameObject.name == "Mirror")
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
        if(gameObject.name == "Dimension")
        {   
            //디멘션토큰 1개이상부터 사용가능
            if (controller.skill_2CurStack != 0 && controller.DimensionCurStack > 0)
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

                    //코르틴 안에서 스킬 발동
                    StartCoroutine(Skill_2Casting());
                }
            }
        }
        
    }


    GameObject skill_2Bullet;
    private void Skill_2()
    {
        if (transform.gameObject.name == "Mirror")
        {
            //생성 이펙트 필요한가
            GameObject gameObject3 = Instantiate(skill_2, ultBulletStartPos.position, ultBulletStartPos.rotation);
        }

        if (transform.gameObject.name == "Dimension")
        {
            //바닥에서만 실행
            RaycastHit hit;
            bool raycastHit = Physics.Raycast(bulletStartPos.transform.position,
                bulletStartPos.transform.forward, out hit, controller.skill_2Range, groundLayer);

            //바닥이 아닌 최대사거리 위치 저장
            Vector3 spawnPoint = bulletStartPos.transform.position + bulletStartPos.transform.forward * controller.skill_2Range;

            //바닥에 쐇을때
            if (raycastHit)
            {
                skill_2Bullet = Instantiate(skill_2, hit.point, transform.rotation);
            }
            //공중에 쐇을때 그 아래 바닥에 생성
            else
            {
                RaycastHit groundHit;
                Physics.Raycast(spawnPoint, Vector3.down, out groundHit, controller.skill_2Range, groundLayer);

                skill_2Bullet = Instantiate(skill_2, groundHit.point, transform.rotation);
            }
        }
    }


    //공격 딜레이용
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



    //스킬1 스택관리용
    /*IEnumerator Skill_1CoolTime()
    {
        mirrorSkill_1Time = Time.time;
        while (true)
        {
            //스택이 최대가 아닐때
            if (controller.skill_1CurStack < controller.skill_1MaxStack)
            {
                //Debug.Log(1);
                if (mirrorSkill_1Time + controller.skill_1CoolTime < Time.time)
                {
                    //Debug.Log(2);
                    controller.skill_1CurStack++;
                    mirrorSkill_1Time = Time.time;
                }
            }
            else
            {
                //Debug.Log(3);
                mirrorSkill_1Time = Time.time;
            }
            //Debug.Log(4);
            yield return new WaitForSeconds(0.1f);
        }
    }*/
    IEnumerator Skill_1CoolTime()
    {
        mirrorSkill_1Time = controller.skill_1CoolTime;
        while (true)
        {
            //스택이 최대가 아닐때
            if (controller.skill_1CurStack < controller.skill_1MaxStack)
            {
                controller.UIData.QCoolImg.gameObject.SetActive(true);
                if (mirrorSkill_1Time > 0)
                {
                    mirrorSkill_1Time -= 0.1f;
                }
                else if(mirrorSkill_1Time <= 0)
                {
                    controller.skill_1CurStack++;
                    mirrorSkill_1Time = controller.skill_1CoolTime;
                }
            }
            else if(controller.skill_1CurStack == controller.skill_1MaxStack)
            {
                if (gameObject.activeSelf)
                {
                    controller.UIData.QCoolImg.gameObject.SetActive(false);
                }
            }
            yield return new WaitForSeconds(0.1f);
        }
    }

    IEnumerator Skill_2CoolTime()
    {
        mirrorSkill_2Time = controller.skill_2CoolTime;
        while (true)
        {
            //스택이 최대가 아닐때
            if (controller.skill_2CurStack < controller.skill_2MaxStack)
            {
                controller.UIData.ECoolImg.gameObject.SetActive(true);
                if (mirrorSkill_2Time > 0)
                {
                    mirrorSkill_2Time -= 0.1f;
                }
                else if (mirrorSkill_2Time <= 0)
                {
                    controller.skill_2CurStack++;
                    mirrorSkill_2Time = controller.skill_2CoolTime;
                }
            }
            else if (controller.skill_2CurStack == controller.skill_2MaxStack)
            {
                if (gameObject.activeSelf)
                {
                    controller.UIData.ECoolImg.gameObject.SetActive(false);
                }
            }
            yield return new WaitForSeconds(0.1f);
        }
    }
    /*{
        mirrorSkill_2Time = Time.time;
        while (true)
        {
            //스택이 최대가 아닐때
            if (controller.skill_2CurStack < controller.skill_2MaxStack)
            {
                if (mirrorSkill_2Time + controller.skill_2CoolTime < Time.time)
                {
                    controller.skill_2CurStack++;
                    mirrorSkill_2Time = Time.time;
                }
            }
            else
            {
                mirrorSkill_2Time = Time.time;
            }
            yield return new WaitForSeconds(0.1f);
        }
    }*/



    /*private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(bulletStartPos.transform.position, bulletStartPos.transform.position + bulletStartPos.transform.forward * controller.skill_1Range);
    }*/
    /*public void OnDisable()
    {
        Debug.Log("Disable");
    }*/
}
