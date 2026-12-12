using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerScore : MonoBehaviour
{
    public int score = 0;
    [SerializeField] private string resultSceneName = "TexsScene";
    [SerializeField] private float deadLine = -5.5f;

    private bool isDead = false;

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

        SceneManager.LoadScene(resultSceneName);
    }

    private void OnDestroy()
    {
        PlayerPrefs.Save();
    }
}