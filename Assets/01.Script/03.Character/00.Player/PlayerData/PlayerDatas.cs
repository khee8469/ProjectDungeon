using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Player", fileName = "PlayerData")]
public class PlayerDatas : ScriptableObject
{
    [SerializeField] private int hp;
    public int Hp { get { return hp; } }
    [SerializeField] private int damage;
    public int Damage { get { return damage; } }
    [SerializeField] private int defense;
    public int Defense { get { return defense; } }
    [SerializeField] private float critical;
    public float Criticl { get { return critical; } }
    [SerializeField] private float criticalDamage;
    public float CiriticalDamage { get { return criticalDamage; } }
    [SerializeField] private float moveSpeed;
    public float MoveSpeed { get {  return moveSpeed; } }
}
