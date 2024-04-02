using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerDatas
{
    [Header("PlayerState")]
    public int hp;
    public int damage;
    public int defense;
    public float critical;
    public float criticalDamage;
    public float moveSpeed;
    public float range;
    public float areaRange;
    public float projectileSpeed;
    public float attackCoolTime;
    public int curStack;


    [Header("Skill_1")]
    public int damageSkill_1;
    public float rangeSkill_1;
    public float areaRangeSkill_1;
    //public Vector3 createPosSkill_1;
    public float projectileSpeedSkill_1;
    public int maxStackSkill_1;
    public float coolTimeSkill_1;
    /*public float preDelaySkill_1;
    public float backDelaySkill_1;
    public Animator animatorSkill_1;*/


    [Header("Skill_2")]
    public int damageSkill_2;
    public float rangeSkill_2;
    public float areaRangeSkill_2;
    //public Vector3 createPosSkill_2;
    public float projectileSpeedSkill_2;
    public int maxStackSkill_2;
    public float coolTimeSkill_2;
    /*public float preDelaySkill_2;
    public float backDelaySkill_2;
    public Animator animatorSkill_2;*/
}

public partial class GameData
{
    public List<PlayerData> playerDatas = new List<PlayerData>();

    public void SetPlayerData(PlayerData datas)
    {   
        //
        if(playerDatas == null)
            playerDatas = new List<PlayerData>();
        playerDatas.Add(datas);
    }
    public PlayerData GetPlayerData(int idx)
    {
        if (playerDatas.Count <= idx)
            return null;
        return playerDatas[idx];
    }
}