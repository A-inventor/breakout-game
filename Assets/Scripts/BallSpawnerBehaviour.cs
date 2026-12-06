
using Unity.VisualScripting;
using UnityEngine;

public class BallSpawnerBehaviour : MonoBehaviour
{
    public Ball ball;

    private Ball ballClone;
    private Ball originalBall;
    private bool extraBallSpawned = false;

    void Start()
    {
        originalBall = FindObjectOfType<Ball>();
    }

    void Update()
    {
        if (originalBall != null && originalBall.score > 200 && !extraBallSpawned)
        {
            SpawnBall();
        }
    }

    void SpawnBall()
    {
        extraBallSpawned = true;

        ballClone = Instantiate(ball);
        ballClone.isClone = true;
        ballClone.transform.position = transform.position;

        ballClone.gameObject.SetActive(true);
    }
}
