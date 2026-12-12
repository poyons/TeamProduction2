using System.Collections.Generic;
using UnityEngine;

public class GhostRecorder : MonoBehaviour
{
    private List<float> ghostX = new List<float>();
    private List<float> ghostY = new List<float>();
    private Rigidbody2D rb;
    private bool isRecording = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (!isRecording)
        {
            return;
        }
        ghostX.Add(rb.position.x);
        ghostY.Add(rb.position.y);
    }

    public void StopRecording()
    {
        isRecording = false;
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
