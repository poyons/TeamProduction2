using UnityEngine;

public class PipeDestroy : MonoBehaviour
{
    private GameObject target;

    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player");
    }
    void Update()
    {
        if (target == null) return;

        if (transform.position.x < target.transform.position.x-10 )
        {
            Destroy(gameObject);
        }
    }
}
