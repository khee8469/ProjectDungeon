using System.Collections;

using UnityEngine;

public class MirrorBullet : Bullet, IDamagable
{
    [SerializeField] PlayerController controller;
    //플레이어의 공격감지
    [SerializeField] LayerMask bulletLayer;
    [SerializeField] LayerMask mirrorLayer;
    [SerializeField] LayerMask monsterLayer;

    [SerializeField] ulong hp;
    [SerializeField] GameObject mirror2;

    int maxCount = 2;
    int curCount;

    [SerializeField] Transform a;
    [SerializeField] Transform b;

    Collider[] colliders = new Collider[10];

    private void Awake()
    {
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        bulletLayer = (1 << LayerMask.NameToLayer("Bullet"));
        mirrorLayer = (1 << LayerMask.NameToLayer("Mirror"));
        monsterLayer = (1 << LayerMask.NameToLayer("Monster"));
    }
    private void Start()
    {
        hp = 3;
        StartCoroutine(AutoDestroy());

        /*//오디오 출력
        controller.AudioManager.PlaySfx(AudioManager.Sfx.MirrorSkill_1Sound);*/
    }


    //감지해서 적한테 발사
    private void OnTriggerEnter(Collider collider)
    {
        //Bullet layer만 복사
        if (((1 << collider.gameObject.layer) & bulletLayer) != 0)
        {
            //총알 정보저장
            GameObject gameObject = collider.gameObject;

            //미러먼저 탐색
            int size1 = Physics.OverlapSphereNonAlloc(transform.position, controller.skill_1AreaRange, colliders, mirrorLayer);

            for (int i = 0; i < size1; i++)
            {
                // 자기 자신인 경우 건너뛰기
                if (colliders[i].gameObject == transform.gameObject || colliders[i] == null)
                    continue;


                if(gameObject.name == "DimensionBall(Clone)")
                {
                    GameObject reflect = Instantiate(gameObject, colliders[i].transform.position, UnityEngine.Quaternion.identity );
                    //이름 복사
                    reflect.gameObject.name = gameObject.name;
                    
                    //생성된 bullet의 데미지1.2배로 증가
                    Bullet bullet = reflect.GetComponent<Bullet>();
                    if (bullet != null)
                        bullet.SetDamageMultiplier(controller.skill_1DamagePer);

                    curCount++;
                    if (curCount >= maxCount) // 생성 카운트가 최대값에 도달하면 반복 중단
                    {
                        //Debug.Log(curCount);
                        break;
                    }
                }

                //icebullet일떄
                else
                {
                    //몬스터방향으로 총알 생성
                    Vector3 bulletDir = (colliders[i].transform.position - transform.position).normalized;
                    GameObject reflect = Instantiate(gameObject, transform.position, Quaternion.LookRotation(bulletDir));
                    //reflect.gameObject.name = gameObject.name;
                    //거울이 생성되는 총알에 반응 안하게 잠시 레이어 교체
                    StartCoroutine(LayerChange(reflect));

                    //생성된 bullet의 데미지1.2배로 증가
                    Bullet bullet = reflect.GetComponent<Bullet>();
                    if (bullet != null)
                        bullet.SetDamageMultiplier(controller.skill_1DamagePer);

                    curCount++;
                    if (curCount >= maxCount) // 생성 카운트가 최대값에 도달하면 반복 중단
                    {
                        break;
                    }
                    //총알 삭제
                    Destroy(gameObject,0.1f);
                }
            }
            //범위안에 미러가 없다면
            if (curCount < maxCount)
            {
                //몬스터 탐색
                int size2 = Physics.OverlapSphereNonAlloc(transform.position, controller.skill_1AreaRange, colliders, monsterLayer);

                for (int i = 0; i < size2; i++)
                {
                    // 자기 자신인 경우 건너뛰기
                    if (colliders[i].gameObject == transform.gameObject || colliders[i] == null)
                        continue;

                    if (gameObject.name == "DimensionBall(Clone)")
                    {
                        GameObject reflect = Instantiate(gameObject, colliders[i].transform.position, UnityEngine.Quaternion.identity);
                        reflect.gameObject.name = gameObject.name;
                        /*//거울이 생성되는 총알에 반응 안하게 잠시 레이어 교체
                        StartCoroutine(LayerChange(reflect));*/

                        //생성된 bullet의 데미지1.2배로 증가
                        Bullet bullet = reflect.GetComponent<Bullet>();
                        if (bullet != null)
                            bullet.SetDamageMultiplier(controller.skill_1DamagePer);

                        curCount++;
                        if (curCount >= maxCount) // 생성 카운트가 최대값에 도달하면 반복 중단
                        {
                            break;
                        }
                    }

                    //icebullet일떄
                    else
                    {
                        //바닥이아닌 수평으로 쏘기
                        Vector3 monsterOffset = new Vector3(colliders[i].transform.position.x, transform.position.y, colliders[i].transform.position.z);
                        //몬스터방향으로 총알 생성
                        Vector3 bulletDir = (monsterOffset - transform.position).normalized;
                        GameObject reflect = Instantiate(gameObject, transform.position, Quaternion.LookRotation(bulletDir));

                        //거울이 생성되는 총알에 반응 안하게 잠시 레이어 교체
                        StartCoroutine(LayerChange(reflect));

                        //생성된 bullet의 데미지1.2배로 증가
                        Bullet bullet = reflect.GetComponent<Bullet>();
                        if (bullet != null)
                            bullet.SetDamageMultiplier(controller.skill_1DamagePer);

                        curCount++;
                        if (curCount >= maxCount) // 생성 카운트가 최대값에 도달하면 반복 중단
                        {
                            break;
                        }
                        //총알 삭제
                        Destroy(gameObject,0.1f);
                    }
                }
            }
            curCount = 0;
            
            //거울 체력 감소
            TakeDamage(1,0);
        }
    }

    public void TakeDamage(ulong damage, int strength)
    {
        hp -= damage;
        //Debug.Log(hp);
        if (hp == 0)
        {
            Destroy(transform.gameObject);

            //오디오 출력
            controller.AudioManager.PlaySfx(AudioManager.Sfx.MirrorSkill_1Destroy);

            //2번 실행
            for (int i =0; i<2; i++)
            {
                //랜덤방향에 생성
                Vector3 ranDir = transform.position + Random.insideUnitSphere * 3;//범위
                Vector3 dir = (ranDir - transform.position).normalized;
                //생성위치
                Vector3 spawnPoint = transform.position + dir * 3;
                spawnPoint.y = transform.position.y;

                Instantiate(mirror2, spawnPoint, Quaternion.identity);
            }
        }
    }

    IEnumerator AutoDestroy()
    {
        yield return new WaitForSeconds(controller.skill_1Duration);
        //오디오 출력
        controller.AudioManager.PlaySfx(AudioManager.Sfx.MirrorSkill_1Destroy);
        Destroy(gameObject);
    }

    IEnumerator LayerChange(GameObject gameObject)
    {
        gameObject.layer = 0;
        yield return new WaitForSeconds(0.01f);
        if(gameObject != null)
        {
            gameObject.layer = 9;
        }
    }

    /*private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, controller.skill_1AreaRange);
    }*/
}

