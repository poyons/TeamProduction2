using System;
using UnityEngine;

public class PlayerScore : MonoBehaviour
{
    public int score = 0; //今の点数
    public Action deadEvent; //死んだときに実行する処理（GameOver が登録する）
    [SerializeField] private float deadLine = -5.5f; //これより下に落ちたら死ぬ

    private bool isDead = false;

    private void Update()
    {
        if (this.transform.position.y < deadLine)
        {
            Dead();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "ScoreTrigger")
        {
            score++; //土管の間を通ったら1点
        }
        if (collision.gameObject.tag == "Pipe")
        {
            Dead(); //土管に当たったら死ぬ
        }
    }

    private void Dead()
    {
        if (isDead)
        {
            return; //2回目以降は何もしない
        }
        isDead = true;

        if (deadEvent != null)
        {
            deadEvent();
        }
    }
}
