using UnityEngine;

public class Level1Handler : MonoBehaviour
{
    [SerializeField] private GameObject ballPrefab;

    private Vector3 ball1Position;
    private Quaternion ball1Rotation;

    private Vector3 ball2Position;
    private Quaternion ball2Rotation;

    private bool spawnBall1 = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject ball1 = GameObject.FindGameObjectWithTag("Ball 1");
        GameObject ball2 = GameObject.FindGameObjectWithTag("Ball 2");

        ball1Position = ball1.transform.position;
        ball1Rotation = ball1.transform.rotation;

        ball2Position = ball2.transform.position;
        ball2Rotation = ball2.transform.rotation;

        Destroy(ball1);
        Destroy(ball2);

        SpawnBall();

        InvokeRepeating(nameof(SpawnBall), 5f, 5f);
    }

    void SpawnBall()
    {
        if (spawnBall1)
        {
            Instantiate(ballPrefab, ball1Position, ball1Rotation);
        }
        else
        {
            Instantiate(ballPrefab, ball2Position, ball2Rotation);
        }

        spawnBall1 = !spawnBall1;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
