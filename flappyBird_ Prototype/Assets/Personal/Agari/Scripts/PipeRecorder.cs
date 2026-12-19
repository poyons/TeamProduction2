using System.Collections.Generic;
using UnityEngine;

public class PipeRecorder : MonoBehaviour
{
    private List<Transform> knownPipes = new List<Transform>(); //もう記録した土管の親
    private List<float> pipeX = new List<float>(); //記録した土管のx座標
    private List<float> pipeY = new List<float>(); //記録した土管のy座標

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag != "ScoreTrigger" && collision.gameObject.tag != "Pipe") //触れた土管だけを記録する。毎フレーム探さない
        {
            return;
        }

        Transform root = collision.transform.parent; //上の土管・下の土管・点数判定をまとめている親
        if (root == null)
        {
            return;
        }
        if (knownPipes.Exists((known) => known == root)) //同じ土管の2回目以降は足さない
        {
            return;
        }

        knownPipes.Add(root);
        pipeX.Add(root.position.x);
        pipeY.Add(root.position.y);
    }

    public List<float> GetPipeX()
    {
        return pipeX;
    }

    public List<float> GetPipeY()
    {
        return pipeY;
    }
}
