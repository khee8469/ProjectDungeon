using System.Collections;
using System.Collections.Generic;
using System.Threading;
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


    private void Awake()
    {
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        monsterLayer = (1 << LayerMask.NameToLayer("Monster"));
    }

    private void Start()
    {
        Destroy(gameObject, 5);

        StartCoroutine(PrefabCreate());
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
            if (!controller.PlayerAttack.CriticalCheck)
                monster.TakeDamage((int)(controller.damage * controller.skill_2DamagePer * damageMultiplier), controller.strength);
            else//크리티컬
                monster.TakeDamage((int)(controller.damage * controller.skill_2DamagePer * controller.criticalDamage * damageMultiplier), controller.strength);
            yield return new WaitForSeconds(0.5f);
        }
    }

    IEnumerator PrefabCreate()
    {
        if (controller.dimensionCurStack > 0)
        {
            GameObject gameObject = Instantiate(stack1);
        }
        yield return new WaitForSeconds(0.5f);
        if (controller.dimensionCurStack > 1)
        {
            GameObject gameObject = Instantiate(stack2);
        }
        yield return new WaitForSeconds(0.5f);
        if (controller.dimensionCurStack > 2)
        {
            GameObject gameObject = Instantiate(stack3);
        }
        yield return new WaitForSeconds(0.5f);
        if (controller.dimensionCurStack > 3)
        {
            GameObject gameObject = Instantiate(stack4);
        }
        yield return new WaitForSeconds(0.5f);
        if (controller.dimensionCurStack > 3)
        {
            GameObject gameObject = Instantiate(stack5);
        }
        //모두 사용
        controller.dimensionCurStack = 0;
    }
}