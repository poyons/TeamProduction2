using System.Collections.Generic;
using UnityEngine;

public class GhostRecorder : MonoBehaviour
{
    private List<float> ghostX = new List<float>(); //記録したx座標
    private List<float> ghostY = new List<float>(); //記録したy座標
    private Rigidbody2D rb;
    private bool isRecording = true; //false になったら記録をやめる

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (!isRecording)
        {
            return;
        }
        ghostX.Add(rb.position.x); //物理の1コマごとに今の位置を足す
        ghostY.Add(rb.position.y);
    }

    public void StopRecording()
    {
        isRecording = false; //死んだときに GameOver から呼ばれる
    }

    public List<float> GetGhostX()
    {
        return ghostX;
    }

    public List<float> GetGhostY()
    {
        return ghostY;
    }
}
