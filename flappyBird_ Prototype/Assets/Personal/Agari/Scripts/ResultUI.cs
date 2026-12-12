using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreValue;
    [SerializeField] private TextMeshProUGUI highScoreValue;
    [SerializeField] private TextMeshProUGUI rankingText;
    [SerializeField] private string gameSceneName = "Character asset";

    void Start()
    {
        scoreValue.text = PlayerPrefs.GetInt("Score", 0).ToString();
        highScoreValue.text = PlayerPrefs.GetInt("HighScore", 0).ToString();
        ShowRanking();
    }

    private void ShowRanking()
    {
        if (rankingText == null)
        {
            return;
        }

        RankingData rankingData = new RankingData();
        rankingData.Load();
        int rank = PlayerPrefs.GetInt("Rank", 0);

        string text = "";
        for (int i = 0; i < rankingData.Entries.Count; i++)
        {
            text = text + (i + 1) + ".  " + rankingData.Entries[i].Score;
            if (i + 1 == rank)
            {
                text = text + "  NEW";
            }
            text = text + "\n";
        }
        rankingText.text = text;
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }
}
