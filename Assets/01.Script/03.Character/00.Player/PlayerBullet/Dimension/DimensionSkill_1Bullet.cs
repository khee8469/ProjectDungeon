using System.Collections;
using Unity.VisualScripting;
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
    [SerializeField] GameObject stack1;
    [SerializeField] GameObject stack2;
    [SerializeField] GameObject stack3;
    [SerializeField] GameObject stack4;




    void Start()
    {
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        monsterLayer = (1 << LayerMask.NameToLayer("Monster"));
        lastPos = transform.position + new Vector3(0, 1.5f, 0);
        StartCoroutine(UpNiddle());
    }



    private void OnTriggerEnter(Collider collider)
    {
        if (((1 << collider.gameObject.layer) & monsterLayer) != 0)
        {
            StartCoroutine(Restriction(collider)); //속박

            IDamagable monster = collider.GetComponent<IDamagable>();
            if (monster != null)
            {
                if (!controller.PlayerAttack.CriticalCheck)
                    monster.TakeDamage((int)(controller.damage * controller.skill_1DamagePer * damageMultiplier), controller.strength);
                else//크리티컬
                    monster.TakeDamage((int)(controller.damage * controller.skill_1DamagePer * controller.criticalDamage * damageMultiplier), controller.strength);
            }
        }
    }

    public void Combo2()
    {
        
    }

    public void Combo3()
    {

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
        while (time < 5) // 속박시간
        {
            time += Time.deltaTime;
            collider.transform.position = new Vector3(pos.x, transform.position.y, pos.z);
            yield return null;
        }

        //네비메시로 움직이는 몬스터 속박용
        NavMeshAgent nav = collider.GetComponent<NavMeshAgent>();
        monsterOriginSpeed = nav.speed;
        nav.speed = 0;
        collider.transform.position = new Vector3(pos.x, transform.position.y, pos.z);
        yield return new WaitForSeconds(3f); // 3초 동안 대기
        nav.speed = monsterOriginSpeed;
    }
}
