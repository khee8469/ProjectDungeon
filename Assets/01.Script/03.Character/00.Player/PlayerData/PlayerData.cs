using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Player", fileName = "PlayerData")]
public class PlayerData : ScriptableObject
{
    [Header("PlayerState")]
    [SerializeField] private ulong curHp;
    public ulong CurHp { get { return curHp; } }

    [SerializeField] private ulong maxHp;
    public ulong MaxHp { get { return maxHp; } }

    [SerializeField] private ulong damage;
    public ulong Damage { get { return damage; } }

    [SerializeField] private ulong defense;
    public ulong Defense { get { return defense; } }

    [SerializeField] private float critical;
    public float Critical { get { return critical; } }

    [SerializeField] private float criticalDamage;
    public float CiriticalDamage { get { return criticalDamage; } }

    [SerializeField] private float moveSpeed;
    public float MoveSpeed { get { return moveSpeed; } }

    /*[SerializeField] private int strength;
    public int Strength { get { return strength; } }*/




    [Header("NormalAttack")]

    [SerializeField] private float normalDamagePer;
    public float NormalDamagePer { get { return normalDamagePer; } }

    [SerializeField] private float normalRange;
    public float NormalRange { get { return normalRange; } }

    [SerializeField] private float normalAreaRange;
    public float NormalAreaRange {  get { return normalAreaRange; } }

    [SerializeField] private float normalProjectileSpeed;
    public float NormalProjectileSpeed { get {  return normalProjectileSpeed; } }

    [SerializeField] private float normalCoolTime;
    public float NormalCoolTime { get {  return normalCoolTime; } }

    [SerializeField] private float normalDuration;
    public float NormalDuration { get { return normalDuration; } }

    [SerializeField] private float normalPreDelay;
    public float NormalPreDelay { get { return normalPreDelay; } }

    [SerializeField] private int normalStrength;
    public int NormalStrength { get { return normalStrength; } }







    [Header("Skill_1")]
    [SerializeField] private float skill_1DamagePer;
    public float Skill_1DamagePer { get { return skill_1DamagePer; } }

    [SerializeField] private float skill_1Range;
    public float Skill_1Range { get { return skill_1Range; } }

    [SerializeField] private float skill_1AreaRange;
    public float Skill_1AreaRange { get { return skill_1AreaRange; } }

    [SerializeField] private float skill_1ProjectileSpeed;
    public float Skill_1ProjectileSpeed { get { return skill_1ProjectileSpeed; } }

    [SerializeField] private int skill_1CurStack;
    public int Skill_1CurStack { get { return skill_1CurStack; } }

    [SerializeField] private int skill_1MaxStack;
    public int Skill_1MaxStack { get { return skill_1MaxStack; } }

    [SerializeField] private float skill_1CoolTime;
    public float Skill_1CoolTime { get { return skill_1CoolTime; } }

    [SerializeField] private float skill_1Duration;
    public float Skill_1Duration { get { return skill_1Duration; } }

    [SerializeField] private float skill_1PreDelay;
    public float Skill_1PreDelay { get { return skill_1PreDelay; } }

    [SerializeField] private int skill_1Strength;
    public int Skill_1Strength { get { return skill_1Strength; } }








    [Header("Skill_2")]
    [SerializeField] private float skill_2DamagePer;
    public float Skill_2DamagePer { get { return skill_2DamagePer; } }

    [SerializeField] private float skill_2Range;
    public float Skill_2Range { get { return skill_2Range; } }

    [SerializeField] private float skill_2AreaRange;
    public float Skill_2AreaRange { get { return skill_2AreaRange; } }

    [SerializeField] private float skill_2ProjectileSpeed;
    public float Skill_2ProjectileSpeed { get { return skill_2ProjectileSpeed; } }

    [SerializeField] private int skill_2CurStack;
    public int Skill_2CurStack { get { return skill_2CurStack; } }

    [SerializeField] private int skill_2MaxStack;
    public int Skill_2MaxStack { get { return skill_2MaxStack; } }

    [SerializeField] private float skill_2CoolTime;
    public float Skill_2CoolTime { get { return skill_2CoolTime; } }

    [SerializeField] private float skill_2Duration;
    public float Skill_2Duration { get { return skill_2Duration; } }

    [SerializeField] private float skill_2PreDelay;
    public float Skill_2PreDelay { get { return skill_2PreDelay; } }

    [SerializeField] private int skill_2Strength;
    public int Skill_2Strength { get { return skill_2Strength; } }







    [Header("MirrorPassive")]
    [SerializeField] private float objectDuration;
    public float ObjectDuration { get { return objectDuration; } }


    [Header("DimensionPassive")]
    [SerializeField] private int dimensionCurStack;
    public int DimensionCurStack { get { return dimensionCurStack; } }

    [SerializeField] private int dimensionMaxStack;
    public int DimensionMaxStack { get { return dimensionMaxStack; } }
}
