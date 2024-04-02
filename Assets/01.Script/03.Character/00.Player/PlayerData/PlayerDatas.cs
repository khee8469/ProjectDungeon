using System;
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
        if (playerDatas == null)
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

//for (int i = 0; i < playerData.Length; i++)
//    playerData[i] = new PlayerData();

//playerData[0].hp = 100;
//playerData[0].damage = 5;
//playerData[0].defense = 5;
//playerData[0].critical = 10;
//playerData[0].criticalDamage = 1.5f;
//playerData[0].moveSpeed = 10;

//playerData[1].hp = 70;
//playerData[1].damage = 5;
//playerData[1].defense = 5;
//playerData[1].critical = 10;
//playerData[1].criticalDamage = 1.5f;
//playerData[1].moveSpeed = 10;

//playerData[2].hp = 50;
//playerData[2].damage = 5;
//playerData[2].defense = 5;
//playerData[2].critical = 10;
//playerData[2].criticalDamage = 1.5f;
//playerData[2].moveSpeed = 10;