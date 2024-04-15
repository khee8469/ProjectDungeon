using System.Collections;
using UnityEngine;

public class DimensionStackBullet : Bullet
{
    [SerializeField] PlayerController controller;
    [SerializeField] LayerMask monsterLayer;


    private void Start()
    {
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        monsterLayer = (1 << LayerMask.NameToLayer("Monster"));
    }


    Collider[] colliders = new Collider[10];
    public void Damage()
    {

        int size = Physics.OverlapSphereNonAlloc(transform.position, controller.skill_1AreaRange, colliders, monsterLayer);
        for (int i = 0; i < size; i++)
        {
            IDamagable monster = colliders[i].GetComponent<IDamagable>();
            if (monster != null)
            {
                if (!controller.PlayerAttack.CriticalCheck)
                    monster.TakeDamage((ulong)(controller.damage * controller.skill_1DamagePer), controller.skill_1Strength);
                else//크리티컬
                    monster.TakeDamage((ulong)(controller.damage * controller.skill_1DamagePer * controller.criticalDamage), controller.skill_1Strength);
            }
        }
    }

}
