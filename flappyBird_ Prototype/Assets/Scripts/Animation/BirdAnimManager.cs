using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdAnimManager : MonoBehaviour
{
    [Header("羽根のGameObjectを3つアタッチする")]
    [SerializeField] private List<GameObject> birdWing;

    [Header("アニメーション設定")]
    [SerializeField] private float wingInterval = 0.2f;

    private int _currentWingIndex = 0;

    private void Start()
    {
        // 羽根が未設定なら終了
        if (birdWing == null || birdWing.Count == 0)
        {
            Debug.LogWarning("羽根のGameObjectが設定されていません");
            return;
        }

        // 最初の羽根を表示し、他は非表示にする
        ShowWing(0);

        StartCoroutine(WingMove());
    }

    /// <summary>
    /// 指定したインデックスの羽根だけを表示する
    /// </summary>
    private void ShowWing(int targetIndex)
    {
        for (int i = 0; i < birdWing.Count; i++)
        {
            if (birdWing[i] != null)
            {
                birdWing[i].SetActive(i == targetIndex);
            }
        }
    }

    /// <summary>
    /// 羽根表示の切り替え
    /// </summary>
    private IEnumerator WingMove()
    {
        while (true)
        {
            yield return new WaitForSeconds(wingInterval);

            // 次の羽根へ進み、最後まで行ったら0に戻る
            _currentWingIndex = (_currentWingIndex + 1) % birdWing.Count;

            ShowWing(_currentWingIndex);
        }
    }
}