using UnityEngine;
using UnityEngine.InputSystem;

public class PipeGenerate : MonoBehaviour
{
    //“yŠÇ‚ÌƒvƒŒƒnƒu
    [SerializeField] private GameObject pipePrefabs;

    [SerializeField] private Transform player;
    //
    [SerializeField] private float spawnDistance = 10f;

    [SerializeField] private float pipeInterval = 5f;
    private float nextPipePosition = 5f;

    [SerializeField] PipeGenerate _pipeGenerate;
    [SerializeField]private Vector3 _targetPosition;

    public void Generate()
    {
        float y = Random.Range(-1, 2);
        float x = player.position.x + spawnDistance;

        Instantiate(pipePrefabs,
            new Vector2(x, y),
            Quaternion.identity);
    }
    //“yŠÇ‚Ì¶¬İ’è

    public void pipeGenerate()
    {
        if (_targetPosition.x < nextPipePosition) return;

        nextPipePosition += pipeInterval;
        _pipeGenerate.Generate();
    }
    private void Update()
    {
        _targetPosition = player.transform.position;
        pipeGenerate();
    }
}
