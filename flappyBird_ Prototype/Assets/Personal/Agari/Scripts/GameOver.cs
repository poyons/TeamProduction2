using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    [SerializeField] private string resultSceneName = "TexsScene"; //結果を出すシーン
    [SerializeField] private int rankingCount = 5; //ランキングに残す件数

    private PlayerScore playerScore;
    private GhostRecorder ghostRecorder;
    private PipeRecorder pipeRecorder;

    private void Start()
    {
        playerScore = GetComponent<PlayerScore>();
        ghostRecorder = GetComponent<GhostRecorder>();
        pipeRecorder = GetComponent<PipeRecorder>();
        playerScore.deadEvent += OnDead; //死んだら OnDead を呼んでもらう
    }

    private void OnDead()
    {
        ghostRecorder.StopRecording();
        PlayerPrefs.SetInt("Score", playerScore.score); //結果の画面で見せる点数

        if (!GameMode.isGhost)
        {
            SaveHighScore();
            SaveRanking(); //Ghostモードの記録はランキングに入れない
        }

        SceneManager.LoadScene(resultSceneName);
    }

    private void SaveHighScore()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (playerScore.score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", playerScore.score);
        }
    }

    private void SaveRanking()
    {
        if (playerScore.score <= 0)
        {
            return; //0点は記録しない
        }

        RankingEntry entry = new RankingEntry();
        entry.Score = playerScore.score;
        entry.GhostX = ghostRecorder.GetGhostX();
        entry.GhostY = ghostRecorder.GetGhostY();
        entry.PipeX = pipeRecorder.GetPipeX();
        entry.PipeY = pipeRecorder.GetPipeY();

        RankingData rankingData = new RankingData();
        rankingData.Load();
        rankingData.AddEntry(entry, rankingCount);
        rankingData.Save();
    }

    private void OnDestroy()
    {
        PlayerPrefs.Save();
    }
}
