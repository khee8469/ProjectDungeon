using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class DimensionSkill_1Bullet : Bullet
{
    [SerializeField] PlayerController controller;
    [SerializeField] LayerMask monsterLayer;
    //맞은 몬스터 위치 조정용
    [SerializeField] float offset;
    //가시 보간용
    Vector3 lastPos;
    float lerpPos;
    //몬스터 정지용
    float monsterOriginSpeed;
    float time;

    //스택마다 프리팹
    [Header("Prefabs")]
    [SerializeField] GameObject stack1;
    [SerializeField] GameObject stack2;
    [SerializeField] GameObject stack3;
    [SerializeField] GameObject stack4;
    //프리팹 위치 보간용
    [Header("Creating Position")]
    [SerializeField] Transform stack1Pos1_1;
    [SerializeField] Transform stack1Pos1_2;
    [SerializeField] Transform stack2Pos2_1;
    [SerializeField] Transform stack2Pos2_2;
    [SerializeField] Transform stack3Pos3_1;
    [SerializeField] Transform stack3Pos3_2;
    [SerializeField] Transform stack3Pos4_2;
    [SerializeField] Transform stack3Pos4_3;

    bool isAttack;


    private void Awake()
    {
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        monsterLayer = (1 << LayerMask.NameToLayer("Monster"));
        lastPos = transform.position + new Vector3(0, 1.5f, 0);

    }

    private void Start()
    {
        StartCoroutine(UpNiddle());
        Destroy(gameObject, 5);
    }


    /*private void OnTriggerEnter(Collider collider)
    {
        Debug.Log(collider.gameObject.name);
        if(collider.gameObject.layer == LayerMask.NameToLayer("Monster"))
        {
            int temp = 0;
        }
        if (((1 << collider.gameObject.layer) & monsterLayer) != 0)
        {
            StartCoroutine(Restriction(collider)); //속박

            IDamagable monster = collider.GetComponent<IDamagable>();
            if (monster != null)
            {
                if (!controller.PlayerAttack.CriticalCheck)
                    monster.TakeDamage((ulong)(controller.damage * controller.skill_1DamagePer * damageMultiplier), controller.skill_1Strength);
                else//크리티컬
                    monster.TakeDamage((ulong)(controller.damage * controller.skill_1DamagePer * controller.criticalDamage * damageMultiplier), controller.skill_1Strength);
            }
        }
    }*/

    Collider[] colliders = new Collider[10];
    private void OnTriggerEnter(Collider collider)
    {
        if (((1 << collider.gameObject.layer) & monsterLayer) != 0 && !isAttack)
        {
            int size = Physics.OverlapSphereNonAlloc(transform.position, controller.skill_1AreaRange, colliders, monsterLayer);
            for (int i = 0; i < size; i++)
            {
                StartCoroutine(Restriction(collider)); //속박
                IDamagable monster = colliders[i].GetComponent<IDamagable>();
                if (monster != null)
                {
                    if (!controller.PlayerAttack.CriticalCheck)
                        monster.TakeDamage((ulong)(controller.damage * controller.skill_1DamagePer), controller.skill_1Strength);
                    else//크리티컬
                        monster.TakeDamage((ulong)(controller.damage * controller.skill_1DamagePer * controller.criticalDamage), controller.skill_1Strength);
                }
            }
            //다시공격못하게
            isAttack = true;
        }
    }

    public void OnComboChanged(int combo)
    {
        if (combo == 1)
        {
            Debug.Log(1);
            //사운드
            controller.AudioManager.PlaySfx(AudioManager.Sfx.DimensionSkill_1);

            if (controller.DimensionCurStack == 1)
            {
                GameObject object1 = Instantiate(stack1, stack1Pos1_1.position, Quaternion.identity);
                StartCoroutine(Combo1Curve(object1, stack1Pos1_1, stack1Pos1_2, transform));
            }
            else if (controller.DimensionCurStack == 2)
            {
                GameObject object1 = Instantiate(stack1, stack1Pos1_1.position, Quaternion.identity);
                StartCoroutine(Combo1Curve(object1, stack1Pos1_1, stack1Pos1_2, transform));

                GameObject object2 = Instantiate(stack2, stack2Pos2_1.position, Quaternion.identity);
                StartCoroutine(Combo1Curve(object2, stack2Pos2_1, stack2Pos2_2, transform));

            }
            else if (controller.DimensionCurStack >= 3)
            {
                GameObject object1 = Instantiate(stack1, stack1Pos1_1.position, Quaternion.identity);
                StartCoroutine(Combo1Curve(object1, stack1Pos1_1, stack1Pos1_2, transform));

                GameObject object2 = Instantiate(stack2, stack2Pos2_1.position, Quaternion.identity);
                StartCoroutine(Combo1Curve(object2, stack2Pos2_1, stack2Pos2_2, transform));

                GameObject object3 = Instantiate(stack3, stack3Pos3_1.position, Quaternion.identity);
                StartCoroutine(Combo1Curve(object3, stack3Pos3_1, stack3Pos3_2, transform));
            }
        }

        else if (combo == 2)
        {
            Debug.Log(2);
            //사운드
            controller.AudioManager.PlaySfx(AudioManager.Sfx.DimensionSkill_1);

            GameObject object4 = Instantiate(stack4, stack3Pos3_1.position, Quaternion.identity);
            StartCoroutine(Combo1Curve(object4, stack3Pos3_1, stack3Pos4_2, stack3Pos4_3));
        }
    }


    IEnumerator UpNiddle()
    {
        while (lerpPos < 1)
        {
            lerpPos += Time.deltaTime;
            if (lerpPos > 1)
            {
                lerpPos = 1;
            }
            transform.position = Vector3.Lerp(transform.position, lastPos, lerpPos);

            yield return null;
        }
    }

    IEnumerator Restriction(Collider collider)
    {
        Vector3 pos = collider.transform.position;

        //테스트용
        /*while (time < 3) // 속박시간
        {
            time += Time.deltaTime;
            collider.transform.position = new Vector3(pos.x, transform.position.y, pos.z);
            yield return null;
        }*/

        //네비메시로 움직이는 몬스터 속박용
        NavMeshAgent nav = collider.GetComponent<NavMeshAgent>();
        if (nav == null)
            yield break;
        //원래 속도 저장
        monsterOriginSpeed = nav.speed;
        //속도 0으로
        nav.speed = 0;
        //속박
        if (collider != null)
            collider.transform.position = new Vector3(pos.x, transform.position.y, pos.z);
        yield return new WaitForSeconds(3f); // 3초 동안 대기
        if (nav != null)
            //원래속도 복구
            nav.speed = monsterOriginSpeed;

    }

    IEnumerator Combo1Curve(GameObject gameObject, Transform startPos, Transform createPos1, Transform createPos2)
    {
        time = 0f;

        while (true)
        {
            time += Time.deltaTime / 1.5f;
            yield return null;
            Vector3 p4 = Vector3.Lerp(startPos.position, createPos1.position, time);
            Vector3 p5 = Vector3.Lerp(createPos1.position, createPos2.position, time);
            gameObject.transform.position = Vector3.Lerp(p4, p5, time);

            if (time > 1)
            {
                gameObject.GetComponent<DimensionStackBullet>().Damage();
                break;
            }
        }

        Destroy(gameObject);
    }
}
