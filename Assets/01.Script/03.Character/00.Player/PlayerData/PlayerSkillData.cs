using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/PlayerSkill", fileName = "PlayerSkillData")]
public class PlayerSkillData : ScriptableObject
{
    [SerializeField] private int damage;
    public int Damage { get { return damage; } }

    [SerializeField] private float range;

    [SerializeField] private Vector3 createPos;

    [SerializeField] private float speed;


    [SerializeField] private int maxStack;
    public int MaxStack { get { return maxStack; } }

    [SerializeField] private float coolTime;
    public float CoolTime { get {  return coolTime; } }

    [SerializeField] private float preDelay;
    public float PreDelay { get { return preDelay; } }

    [SerializeField] private float backDelay;
    public float BackDelay { get { return backDelay; } }

    [SerializeField] private Animator animator;
    public Animator Animator { get {  return animator; } }


}
