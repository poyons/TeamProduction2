using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class RankingData
{
    public List<RankingEntry> Entries = new List<RankingEntry>(); //点数の高い順に並べた記録

    public void AddEntry(RankingEntry newEntry, int maxCount)
    {
        List<RankingEntry> newEntries = new List<RankingEntry>();
        bool isAdded = false;
        foreach (RankingEntry entry in Entries)
        {
            if (!isAdded && newEntry.Score > entry.Score)
            {
                newEntries.Add(newEntry); //自分より低い点数の手前に入れる
                isAdded = true;
            }
            newEntries.Add(entry);
        }
        if (!isAdded)
        {
            newEntries.Add(newEntry); //一番低いときは最後に入れる
        }

        Entries = new List<RankingEntry>();
        for (int i = 0; i < newEntries.Count && i < maxCount; i++)
        {
            Entries.Add(newEntries[i]); //上位 maxCount 件だけ残す
        }
    }

    public void Save()
    {
        string saveJson = JsonUtility.ToJson(this);
        using (StreamWriter streamWriter = new StreamWriter(GetSavePath()))
        {
            streamWriter.Write(saveJson);
        }
    }

    public void Load()
    {
        string savePath = GetSavePath();
        if (!File.Exists(savePath))
        {
            return; //まだ保存していないときは空のまま
        }

        string loadJson;
        using (StreamReader streamReader = new StreamReader(savePath))
        {
            loadJson = streamReader.ReadToEnd();
        }
        RankingData loadData = JsonUtility.FromJson<RankingData>(loadJson);
        if (loadData != null)
        {
            Entries = loadData.Entries;
        }
    }

    private string GetSavePath()
    {
        return Application.persistentDataPath + "/ranking.bytes";
    }
}
