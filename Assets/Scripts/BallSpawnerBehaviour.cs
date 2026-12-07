
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BallSpawnerBehaviour : MonoBehaviour
{
    public Ball ball;

    private Ball ballClone;
    private Ball originalBall;
    private bool extraBallSpawned = false;
    public GameObject PowerUpPanel;

    void Start()
    {
        originalBall = FindObjectOfType<Ball>();
    }

    void Update()
    {

        PowerUpPanel.SetActive(false);

        if (originalBall != null && originalBall.score > 200 && !extraBallSpawned)
        {
            PowerUpPanel.SetActive(true);

            if (Input.GetKeyDown(KeyCode.Space))
            {
                SpawnBall();
                PowerUpPanel.SetActive(false);
            }

        }
    }

    void SpawnBall()
    {
        extraBallSpawned = true;

        ballClone = Instantiate(ball);
        ballClone.isClone = true;
        ballClone.transform.position = transform.position;

        ballClone.gameObject.SetActive(true);
        Renderer renderer = ballClone.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = Color.green;
        }
    }
}
