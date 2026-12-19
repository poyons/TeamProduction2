using System.Collections.Generic;
using UnityEngine;

public class GhostManager : MonoBehaviour
{
    [SerializeField] private GameObject ghostPrefab;
    [SerializeField] private int ghostCount = 3; //同時に走らせるゴーストの数
    [SerializeField] private float ghostAlpha = 0.4f; //ゴーストの透明さ
    [SerializeField] private int leadFrames = 30; //ゴーストを何フレーム先に進めるか（30フレーム＝約0.6秒、右に約3マス前）

    private List<GameObject> ghosts = new List<GameObject>();
    private List<RankingEntry> ghostEntries = new List<RankingEntry>();
    private int frame = 0; //ゴーストを動かしてから経った物理のフレーム数

    private void Start()
    {
        if (!GameMode.isGhost)
        {
            return;
        }

        RankingData rankingData = new RankingData();
        rankingData.Load();

        for (int i = 0; i < rankingData.Entries.Count && i < ghostCount; i++)
        {
            RankingEntry entry = rankingData.Entries[i];
            if (entry.GhostY.Count > leadFrames) //先に進めたぶんより短い記録は使えない
            {
                GameObject ghost = Instantiate(ghostPrefab, new Vector3(entry.GhostX[leadFrames], entry.GhostY[leadFrames], 0), Quaternion.identity);
                SpriteRenderer spriteRenderer = ghost.GetComponent<SpriteRenderer>();
                Color color = spriteRenderer.color;
                color.a = ghostAlpha;
                spriteRenderer.color = color;
                ghosts.Add(ghost);
                ghostEntries.Add(entry);
            }
        }
    }

    private void FixedUpdate()
    {
        for (int i = 0; i < ghosts.Count; i++)
        {
            RankingEntry entry = ghostEntries[i];
            int index = frame + leadFrames; //自分より leadFrames コマ先の記録を読む＝ゴーストが前を走る
            if (index < entry.GhostY.Count)
            {
                ghosts[i].transform.position = new Vector3(entry.GhostX[index], entry.GhostY[index], 0);
            }
            else
            {
                ghosts[i].SetActive(false); //記録の終わりまで走ったら消す
            }
        }
        frame++;
    }
}
