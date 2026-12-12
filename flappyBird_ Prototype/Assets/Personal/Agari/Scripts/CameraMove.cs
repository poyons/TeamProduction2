using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [SerializeField] private float CameraSpeed = 5f;
    void Update()
    {
        transform.Translate(new Vector3(CameraSpeed, 0, 0) * Time.deltaTime);
    }
}
