using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class RankingEntry
{
    public int Score;
    public List<float> GhostX = new List<float>();
    public List<float> GhostY = new List<float>();
}

[Serializable]
public class RankingData
{
    public List<RankingEntry> Entries = new List<RankingEntry>();

    public int AddEntry(RankingEntry newEntry, int maxCount)
    {
        List<RankingEntry> newEntries = new List<RankingEntry>();
        bool isAdded = false;
        foreach (RankingEntry entry in Entries)
        {
            if (!isAdded && newEntry.Score > entry.Score)
            {
                newEntries.Add(newEntry);
                isAdded = true;
            }
            newEntries.Add(entry);
        }
        if (!isAdded)
        {
            newEntries.Add(newEntry);
        }

        int rank = 0;
        Entries = new List<RankingEntry>();
        for (int i = 0; i < newEntries.Count && i < maxCount; i++)
        {
            Entries.Add(newEntries[i]);
            if (newEntries[i] == newEntry)
            {
                rank = i + 1;
            }
        }
        return rank;
    }

    public void Save()
    {
        string saveJson = JsonUtility.ToJson(this);
        using (StreamWriter streamWriter = new(GetSavePath()))
        {
            streamWriter.Write(saveJson);
        }
    }

    public void Load()
    {
        string savePath = GetSavePath();
        if (!File.Exists(savePath))
        {
            return;
        }

        string loadJson;
        using (StreamReader streamReader = new StreamReader(savePath))
        {
            loadJson = streamReader.ReadToEnd();
        }
        RankingData loadData = JsonUtility.FromJson<RankingData>(loadJson);
        Entries = loadData.Entries;
    }

    private string GetSavePath()
    {
        return Application.persistentDataPath + "/ranking.bytes";
    }
}
