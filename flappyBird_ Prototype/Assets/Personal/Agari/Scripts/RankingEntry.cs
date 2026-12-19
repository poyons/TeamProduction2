using System;
using System.Collections.Generic;

[Serializable]
public class RankingEntry
{
    public int Score; //その回の点数
    public List<float> GhostX = new List<float>(); //ゴーストの毎フレームのx座標
    public List<float> GhostY = new List<float>(); //ゴーストの毎フレームのy座標
    public List<float> PipeX = new List<float>(); //その回に出会った土管のx座標
    public List<float> PipeY = new List<float>(); //その回に出会った土管のy座標
}
