using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private string rankingSceneName = "Game OverScene"; //点数とランキングの画面があるシーン
    [SerializeField] private GameObject resultCamera; //このシーンのカメラ（ランキング側のカメラに切り替える）

    private void Start()
    {
        StartCoroutine(ShowResult());
    }

    private IEnumerator ShowResult()
    {
        SceneManager.LoadScene(rankingSceneName, LoadSceneMode.Additive); //今のシーンを残したまま、ランキングの画面を重ねる
        yield return null; //重ねたシーンが出来上がるのを1フレーム待つ
        resultCamera.SetActive(false);
        ShowScore();
        ShowRanking();
    }

    private void ShowScore()
    {
        GameObject.Find("Scoer number").GetComponent<TextMeshProUGUI>().text = PlayerPrefs.GetInt("Score", 0).ToString();
        GameObject.Find("HighScoer number").GetComponent<TextMeshProUGUI>().text = PlayerPrefs.GetInt("HighScore", 0).ToString();
    }

    private void ShowRanking()
    {
        RankingData rankingData = new RankingData();
        rankingData.Load();

        Transform content = GameObject.Find("Ranking_1").transform.parent; //ランキングの行が並んでいる入れ物
        Transform lastRow = null;
        int rowCount = 0;
        foreach (Transform row in content)
        {
            lastRow = row; //一番下の行を、足りないときのコピー元にする
            rowCount++;
        }

        int addCount = rankingData.Entries.Count - rowCount;
        for (int i = 0; i < addCount; i++)
        {
            Instantiate(lastRow.gameObject, content); //記録の数に行が足りなければ増やす
        }

        int rank = 0; //上から何行目か
        foreach (Transform row in content)
        {
            TextMeshProUGUI[] texts = row.GetComponentsInChildren<TextMeshProUGUI>();
            texts[0].text = (rank + 1).ToString(); //順位
            if (rank < rankingData.Entries.Count)
            {
                texts[texts.Length - 1].text = rankingData.Entries[rank].Score.ToString(); //点数
            }
            else
            {
                texts[texts.Length - 1].text = "-"; //記録が無い行
            }
            rank++;
        }
    }
}
