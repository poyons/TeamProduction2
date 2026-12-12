using System.Collections.Generic;
using UnityEngine;

public class GhostManager : MonoBehaviour
{
    [SerializeField] private GameObject ghostPrefab;
    [SerializeField] private int ghostCount = 3;
    [SerializeField] private float ghostAlpha = 0.4f;

    private List<GameObject> ghosts = new List<GameObject>();
    private List<RankingEntry> ghostEntries = new List<RankingEntry>();
    private int frame = 0;

    void Start()
    {
        RankingData rankingData = new RankingData();
        rankingData.Load();

        for (int i = 0; i < rankingData.Entries.Count && i < ghostCount; i++)
        {
            RankingEntry entry = rankingData.Entries[i];
            if (entry.GhostY.Count > 0)
            {
                GameObject ghost = Instantiate(ghostPrefab, new Vector2(entry.GhostX[0], entry.GhostY[0]), Quaternion.identity);
                SpriteRenderer spriteRenderer = ghost.GetComponent<SpriteRenderer>();
                Color color = spriteRenderer.color;
                color.a = ghostAlpha;
                spriteRenderer.color = color;
                ghosts.Add(ghost);
                ghostEntries.Add(entry);
            }
        }
    }

    void FixedUpdate()
    {
        for (int i = 0; i < ghosts.Count; i++)
        {
            RankingEntry entry = ghostEntries[i];
            if (frame < entry.GhostY.Count)
            {
                ghosts[i].transform.position = new Vector2(entry.GhostX[frame], entry.GhostY[frame]);
            }
            else
            {
                ghosts[i].SetActive(false);
            }
        }
        frame++;
    }
}
