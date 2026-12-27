using UnityEngine;

public class StoneBall : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.AddComponent<BallRollSound>();
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y < 1)
        {
            Destroy(gameObject);
        }
    }
}
