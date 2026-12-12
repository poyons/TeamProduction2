using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject player;
    void Start()
    {
        
    }

    void Update()
    {
        if (!player.activeSelf)
        {
            Time.timeScale =0f;
            Debug.Log("false");
        }
    }
}
