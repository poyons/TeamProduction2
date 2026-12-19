using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultButton : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Character asset"; //遊ぶシーン
    [SerializeField] private GameObject ghostButton; //Ghostボタン

    private void Start()
    {
        RankingData rankingData = new RankingData();
        rankingData.Load();
        if (rankingData.Entries.Count == 0 || rankingData.Entries[0].GhostX.Count == 0 || rankingData.Entries[0].PipeX.Count == 0)
        {
            ghostButton.SetActive(false); //1位の記録が無いときは Ghostボタンを隠す
        }
    }

    public void PlayDefault()
    {
        GameMode.isGhost = false;
        StartGame();
    }

    public void PlayGhost()
    {
        GameMode.isGhost = true;
        StartGame();
    }

    private void StartGame()
    {
        Time.timeScale = 1f; //止まっていても動かす
        SceneManager.LoadScene(gameSceneName);
    }
}
