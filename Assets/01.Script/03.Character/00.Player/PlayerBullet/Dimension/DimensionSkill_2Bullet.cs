using System.Collections;
using UnityEngine;

public class DimensionSkill_2Bullet : Bullet
{
    [SerializeField] PlayerController controller;
    [SerializeField] LayerMask monsterLayer;

    [SerializeField] GameObject stack1;
    [SerializeField] GameObject stack2;
    [SerializeField] GameObject stack3;
    [SerializeField] GameObject stack4;
    [SerializeField] GameObject stack5;

    [SerializeField] Transform pos1_1;
    [SerializeField] Transform pos1_2;
    [SerializeField] Transform pos2_1;
    [SerializeField] Transform pos2_2;
    [SerializeField] Transform pos3_1;
    [SerializeField] Transform pos3_2;
    [SerializeField] Transform pos4_1;
    [SerializeField] Transform pos4_2;
    [SerializeField] Transform pos5_1;
    [SerializeField] Transform pos5_2;

    float destroyTime;


    private void Awake()
    {
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        monsterLayer = (1 << LayerMask.NameToLayer("Monster"));
    }

    private void Start()
    {
        if (controller.DimensionCurStack ==4)
        {
            destroyTime = 2.9f;
        }
        else
        {
            destroyTime = 0.4f + (controller.DimensionCurStack * 0.5f);
        }
        Destroy(gameObject, destroyTime);


        StartCoroutine(PrefabCreate());
    }

    private void OnDrawGizmos()
    {
        //버프범위
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 5);
    }

    private void OnTriggerEnter(Collider collider)
    {
        //스택사용별로
        if ((1 << collider.gameObject.layer & monsterLayer) != 0)
        {

            IDamagable monster = collider.GetComponent<IDamagable>();

            StartCoroutine(DotDamage(monster));
        }
    }

    IEnumerator DotDamage(IDamagable monster)
    {
        while (monster != null)
        {
            yield return new WaitForSeconds(0.5f);
            if (!controller.PlayerAttack.CriticalCheck)
                monster.TakeDamage((ulong)(controller.damage * controller.skill_2DamagePer * damageMultiplier), controller.skill_2Strength);
            else//크리티컬
                monster.TakeDamage((ulong)(controller.damage * controller.skill_2DamagePer * controller.criticalDamage * damageMultiplier), controller.skill_2Strength);
        }
    }

    IEnumerator PrefabCreate()
    {
        yield return new WaitForSeconds(0.25f);
        if (controller.DimensionCurStack > 0)
        {
            //사운드
            controller.AudioManager.PlaySfx(AudioManager.Sfx.DimensionSkill_1);
            GameObject gameObject = Instantiate(stack1, pos1_1.position, Quaternion.LookRotation((pos1_2.position - pos1_1.position).normalized));
            gameObject.transform.SetParent(transform);
            StartCoroutine(PrefabLerp(gameObject, pos1_1, pos1_2));
        }
        yield return new WaitForSeconds(0.25f);
        if (controller.DimensionCurStack > 1)
        {
            //사운드
            controller.AudioManager.PlaySfx(AudioManager.Sfx.DimensionSkill_1);
            GameObject gameObject = Instantiate(stack2, pos2_1.position, Quaternion.LookRotation((pos2_2.position - pos2_1.position).normalized));
            gameObject.transform.SetParent(transform);
            StartCoroutine(PrefabLerp(gameObject, pos2_1, pos2_2));
        }
        yield return new WaitForSeconds(0.25f);
        if (controller.DimensionCurStack > 2)
        {
            //사운드
            controller.AudioManager.PlaySfx(AudioManager.Sfx.DimensionSkill_1);
            GameObject gameObject = Instantiate(stack3, pos3_1.position, Quaternion.LookRotation((pos3_2.position - pos3_1.position).normalized));
            gameObject.transform.SetParent(transform);
            StartCoroutine(PrefabLerp(gameObject, pos3_1, pos3_2));
        }
        yield return new WaitForSeconds(0.25f);
        if (controller.DimensionCurStack > 3)
        {
            //사운드
            controller.AudioManager.PlaySfx(AudioManager.Sfx.DimensionSkill_1);
            GameObject gameObject = Instantiate(stack4, pos4_1.position, Quaternion.LookRotation((pos4_2.position - pos4_1.position).normalized));
            gameObject.transform.SetParent(transform);
            StartCoroutine(PrefabLerp(gameObject, pos4_1, pos4_2));
        }
        yield return new WaitForSeconds(0.25f);
        if (controller.DimensionCurStack > 3)
        {
            //사운드
            controller.AudioManager.PlaySfx(AudioManager.Sfx.DimensionSkill_1);
            GameObject gameObject = Instantiate(stack5, pos5_1.position, Quaternion.LookRotation((pos5_2.position - pos5_1.position).normalized));
            gameObject.transform.SetParent(transform);
            StartCoroutine(PrefabLerp(gameObject, pos5_1, pos5_2));
        }
        //모두 사용

        while (controller.DimensionCurStack > 0)
        {
            controller.DimensionCurStack--;
        }
    }


    IEnumerator PrefabLerp(GameObject gameObject, Transform pos1, Transform pos2)
    {
        float time = 0f;

        while (true)
        {
            time += Time.deltaTime / 0.25f;
            gameObject.transform.position = Vector3.Lerp(pos1.position, pos2.position, time);
            yield return null;

            if (time > 1)
            {
                break;
            }
        }
    }
}