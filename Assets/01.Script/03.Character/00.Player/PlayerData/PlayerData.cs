using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Player", fileName = "PlayerData")]
public class PlayerData : ScriptableObject
{
    [Header("PlayerState")]
    [SerializeField] private int hp;
    public int Hp { get { return hp; } }
    [SerializeField] private int damage;
    public int Damage { get { return damage; } }

    [SerializeField] private float range;
    public float Range { get { return range; } }

    [SerializeField] private float areaRange;
    public float AreaRange {  get { return areaRange; } }

    [SerializeField] private float attackSpeed;
    public float AttackSpeed { get {  return attackSpeed; } }

    [SerializeField] private float attackCoolTime;
    public float AttackCoolTime { get {  return attackCoolTime; } }

    [SerializeField] private int defense;
    public int Defense { get { return defense; } }
    [SerializeField] private float critical;
    public float Critical { get { return critical; } }
    [SerializeField] private float criticalDamage;
    public float CiriticalDamage { get { return criticalDamage; } }
    [SerializeField] private float moveSpeed;
    public float MoveSpeed { get {  return moveSpeed; } }


    [Header("Skill_1")]
    [SerializeField] private int damageSkill_1;
    public int DamageSkill_1 { get { return damageSkill_1; } }

    [SerializeField] private float rangeSkill_1;
    public float RangeSkill_1 { get { return rangeSkill_1; } }

    [SerializeField] private Vector3 createPosSkill_1;
    public Vector3 CreatePosSkill_1 { get { return createPosSkill_1; } }

    [SerializeField] private float speedSkill_1;
    public float SpeedSkill_1 { get { return speedSkill_1; } }

    [SerializeField] private int maxStackSkill_1;
    public int MaxStackSkill_1 { get { return maxStackSkill_1; } }

    [SerializeField] private float coolTimeSkill_1;
    public float CoolTimeSkill_1 { get { return coolTimeSkill_1; } }

    [SerializeField] private float preDelaySkill_1;
    public float PreDelaySkill_1 { get { return preDelaySkill_1; } }

    [SerializeField] private float backDelaySkill_1;
    public float BackDelaySkill_1 { get { return backDelaySkill_1; } }

    [SerializeField] private Animator animatorSkill_1;
    public Animator AnimatorSkill_1 { get { return animatorSkill_1; } }


    [Header("Skill_2")]
    [SerializeField] private int damageSkill_2;
    public int DamageSkill_2 { get { return damageSkill_2; } }

    [SerializeField] private float rangeSkill_2;
    public float RangeSkill_2 { get { return rangeSkill_2; } }

    [SerializeField] private Vector3 createPosSkill_2;
    public Vector3 CreatePosSkill_2 { get { return createPosSkill_2; } }

    [SerializeField] private float speedSkill_2;
    public float SpeedSkill_2 { get { return speedSkill_2; } }

    [SerializeField] private int maxStackSkill_2;
    public int MaxStackSkill_2 { get { return maxStackSkill_2; } }

    [SerializeField] private float coolTimeSkill_2;
    public float CoolTimeSkill_2 { get { return coolTimeSkill_2; } }

    [SerializeField] private float preDelaySkill_2;
    public float PreDelaySkill_2 { get { return preDelaySkill_2; } }

    [SerializeField] private float backDelaySkill_2;
    public float BackDelaySkill_2 { get { return backDelaySkill_2; } }

    [SerializeField] private Animator animatorSkill_2;
    public Animator AnimatorSkill_2 { get { return animatorSkill_2; } }


    //[Header("Passive")]
}
