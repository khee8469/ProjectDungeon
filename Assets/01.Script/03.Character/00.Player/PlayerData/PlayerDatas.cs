using System;
using System.Collections.Generic;
using UnityEngine;

/*[Serializable]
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
    public float skill_1PreDelay;


    [Header("Skill_2")]
    public float skill_2DamagePer;
    public float skill_2Range;
    public float skill_2AreaRange;
    public float skill_2ProjectileSpeed;
    public float skill_2CoolTime;
    public float skill_2Duration;
    public float Skill_2PreDelay;


    [Header("Passive")]
    public float objectDuration;
    public int curStack;
}*/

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