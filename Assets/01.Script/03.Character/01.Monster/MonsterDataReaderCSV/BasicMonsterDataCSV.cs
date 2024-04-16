using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class GameData
{
    BasicMonsterDataCSV basicMonsterData;
    public BasicMonsterDataCSV basicMonster 
    {
        get 
        {
            if (basicMonsterData == null)
                ReadBasicMoster();
            return basicMonsterData;
        } 
    }
    public void ReadBasicMoster()
    {
        basicMonsterData = new BasicMonsterDataCSV();
        basicMonsterData.ReadData();
    }
}

public class BasicMonsterDataCSV 
{
    List<Dictionary<string, object>> csv;

    public ulong GetAttack(int idx)
    {
        int value = (int)csv[idx]["attack"];
        return (ulong)value;
    }
    public ulong GetHp(int idx)
    {
        int value = (int)csv[idx]["monsterHP"];
        return (ulong)value;
    }
    public ulong GetDef(int idx)
    {
        return (ulong)csv[idx]["defense"];
    }
    public int GetSpeed(int idx)
    {
        return (int)csv[idx]["speed"];
    }
    public int GetEndure(int idx)
    {
        return (int)csv[idx]["endure"];
    }
    public string GetMaterial(int idx)
    {
        return (string)csv[idx]["Material"];
    }
    public int GetLenth()
    {
        return csv.Count;
    }
    public void ReadData()
    {
        if (csv == null)
        {
            csv = CSVReader.Read("Data/Monster/BasicMonsterData");
        }
    }
}
