using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerData
{
    public int hp;
    public int damage;
    public int defense;
    public float critical;
    public float criticalDamage;
    public float moveSpeed;
}

public partial class GameData
{
    public List<PlayerDatas> playerDatas = new List<PlayerDatas>();

    public void SetPlayerData(PlayerDatas datas)
    {   
        if(playerDatas == null)
            playerDatas = new List<PlayerDatas>();
        playerDatas.Add(datas);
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
    }
    public PlayerDatas GetPlayerData(int idx)
    {
        if (playerDatas.Count <= idx)
            return null;
        return playerDatas[idx];
    }
}

