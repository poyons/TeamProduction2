using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreValue;
    [SerializeField] private TextMeshProUGUI highScoreValue;
    [SerializeField] private string gameSceneName = "Character asset";

    void Start()
    {
        scoreValue.text = PlayerPrefs.GetInt("Score", 0).ToString();
        highScoreValue.text = PlayerPrefs.GetInt("HighScore", 0).ToString();
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }
}