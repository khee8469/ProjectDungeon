using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicMonsterDataCSV
{
    List<Dictionary<string, object>> csv;
    public void Reader()
    {
        csv = CSVReader.Read("Data/Monster/BasicMonsterData");
    }
}
