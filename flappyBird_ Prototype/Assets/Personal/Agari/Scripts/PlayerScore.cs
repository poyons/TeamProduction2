using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerScore : MonoBehaviour
{
    public int score = 0;
    [SerializeField] private string resultSceneName = "TexsScene";
    [SerializeField] private float deadLine = -5.5f;
    [SerializeField] private int rankingCount = 5;

    private bool isDead = false;
    private GhostRecorder ghostRecorder;

    void Start()
    {
        ghostRecorder = GetComponent<GhostRecorder>();
    }

    void Update()
    {
        if (transform.position.y < deadLine)
        {
            GameOver();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "ScoreTrigger")
        {
            score++;
        }
        if (collision.gameObject.tag == "Pipe")
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        if (isDead)
        {
            return;
        }
        isDead = true;

        PlayerPrefs.SetInt("Score", score);
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
        }

        SaveRanking();

        SceneManager.LoadScene(resultSceneName);
    }

    private void SaveRanking()
    {
        RankingEntry entry = new RankingEntry();
        entry.Score = score;
        if (ghostRecorder != null)
        {
            ghostRecorder.StopRecording();
            entry.GhostX = ghostRecorder.GetGhostX();
            entry.GhostY = ghostRecorder.GetGhostY();
        }

        RankingData rankingData = new RankingData();
        rankingData.Load();
        int rank = rankingData.AddEntry(entry, rankingCount);
        rankingData.Save();

        PlayerPrefs.SetInt("Rank", rank);
    }

    private void OnDestroy()
    {
        PlayerPrefs.Save();
    }
}
