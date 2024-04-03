using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.HID;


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

    //확인용
    private bool isAttacking;
    public bool IsAttacking { get { return isAttacking; } }

    /*private bool bulletTargeting;
    public bool BulletTargeting { set { bulletTargeting = value; } }*/

    private float lastSkill_1;
    private float lastSkill_2;

    private void Start()
    {
        //미러 위치 조정
        offset = new Vector3(0, 1.5f, 0);
        //딜러용 공격범위
        cosRange = Mathf.Cos(20 * Mathf.Deg2Rad);
    }

    private void OnAttack(InputValue value)
    {
        if (!isAttacking)
        {
            Attack();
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

        if (transform.gameObject.name == "Player")
        {
            //미러용
            //기본구체
            GameObject gameObject = Instantiate(normalAttack, bulletStartPos.position, bulletStartPos.rotation);
        }

        //collider.ClosestPoint(transform.position)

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
                        /*IDamagable monsterDamage = monster.GetComponent<IDamagable>();
                        if (monsterDamage != null)
                            monsterDamage.TakeDamage(controller.damage);*/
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


    IEnumerator Attacking()
    {
        isAttacking = true;
        yield return new WaitForSeconds(0.5f);
        isAttacking = false;
    }

    //explosiveBullet
    private void OnSkill_1()
    {
        if (transform.gameObject.name == "Player")
        {
            if (Time.time > lastSkill_1 + controller.coolTimeSkill_1)
            {
                lastSkill_1 = Time.time;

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
        }

        if (transform.gameObject.name == "Player_1")
        {
            //바닥에서만 실행
            RaycastHit hit;
            bool raycastHit = Physics.Raycast(bulletStartPos.transform.position, bulletStartPos.transform.forward, out hit, controller.rangeSkill_1, groundLayer);

            if (Time.time > lastSkill_1 + controller.coolTimeSkill_1 && raycastHit)
            {
                lastSkill_1 = Time.time;
                

                GameObject gameObject = Instantiate(skill_1, hit.point, Quaternion.identity);
            }
        }
    }

    private void OnSkill_2()
    {
        if (transform.gameObject.name == "Player")
        {
            if (Time.time > lastSkill_2 + controller.coolTimeSkill_2)
            {
                lastSkill_2 = Time.time;

                RaycastHit hit;
                Physics.Raycast(ultBulletStartPos.position, transform.forward, out hit, 10f, groundLayer);

                GameObject gameObject1 = Instantiate(skill_2, ultBulletStartPos.position + new Vector3(2, 1, 0), ultBulletStartPos.rotation);
                GameObject gameObject2 = Instantiate(skill_2, ultBulletStartPos.position + new Vector3(-2, 1, 0), ultBulletStartPos.rotation);
                GameObject gameObject3 = Instantiate(skill_2, ultBulletStartPos.position, ultBulletStartPos.rotation);
            }
        }

        if (transform.gameObject.name == "Player_1")
        {

        }
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(bulletStartPos.transform.position, bulletStartPos.transform.position + bulletStartPos.transform.forward * controller.rangeSkill_1);
    }
}
