using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerDatas
{
    [Header("PlayerState")]
    public int hp;
    public float damage;
    public float defense;
    public float critical;
    public float criticalDamage;
    public float moveSpeed;

    [Header("NormalAttack")]
    public float normalDamagePer;
    public float normalRange;
    public float normalAreaRange;
    public float normalProjectileSpeed;
    public float normalCoolTime;
    public float normalDuration;


    [Header("Skill_1")]
    public float skill_1DamagePer;
    public float skill_1Range;
    public float skill_1AreaRange;
    public float skill_1ProjectileSpeed;
    public float skill_1CoolTime;
    public float skill_1Duration;


    [Header("Skill_2")]
    public float skill_2DamagePer;
    public float skill_2Range;
    public float skill_2AreaRange;
    public float skill_2ProjectileSpeed;
    public float skill_2CoolTime;
    public float skill_2Duration;


    [Header("Passive")]
    public float objectDuration;
    public int curStack;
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