using UnityEngine;

public class PipeReplayer : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject pipePrefab;
    [SerializeField] private float spawnDistance = 10f; //プレイヤーのどれだけ先で土管を出すか
    [SerializeField] private float pipeInterval = 5f; //土管と土管の間隔

    private PipeGenerate pipeGenerate;
    private bool isReplay = false; //記録した土管を並べたあとだけ true
    private float nextPipeX = 0f; //次に自動生成を始めるx座標

    private void Awake()
    {
        if (!GameMode.isGhost)
        {
            return;
        }

        RankingData rankingData = new RankingData();
        rankingData.Load();
        if (rankingData.Entries.Count == 0 || rankingData.Entries[0].PipeX.Count == 0)
        {
            return; //土管の記録が無いときは普通の自動生成のまま
        }

        pipeGenerate = GetComponent<PipeGenerate>();
        pipeGenerate.enabled = false; //記録の土管を並べ終えるまで、ランダム生成は止める
        isReplay = true;

        RankingEntry topEntry = rankingData.Entries[0]; //1位の記録に合わせて土管を並べる
        for (int i = 0; i < topEntry.PipeX.Count; i++)
        {
            Instantiate(pipePrefab, new Vector3(topEntry.PipeX[i], topEntry.PipeY[i], 0), Quaternion.identity);
        }
        nextPipeX = topEntry.PipeX[topEntry.PipeX.Count - 1] + pipeInterval; //記録の最後の土管の次から自動生成
    }

    private void Update()
    {
        if (!isReplay)
        {
            return;
        }

        if (player.transform.position.x + spawnDistance >= nextPipeX)
        {
            pipeGenerate.Generate(); //記録が尽きたあとは、ランダムな土管を足していく
            nextPipeX += pipeInterval;
        }
    }
}
