using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [SerializeField] private float cameraSpeed = 5f; //カメラが右へ進む速さ

    private void Update()
    {
        this.transform.Translate(new Vector3(cameraSpeed, 0, 0) * Time.deltaTime); //1フレームぶん右へ動かす
    }
}
