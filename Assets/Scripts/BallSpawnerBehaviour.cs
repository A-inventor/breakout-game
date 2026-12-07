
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

    // sets the variable original ball to the object ball thats in unity 
    void Start()
    {
        originalBall = FindObjectOfType<Ball>();
    }

    // sets the powerup panel to false and then check if the score is over 200, if it is then the panel will pop up and the player will be able to press space to activate the intro panel again and spawn the new ball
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

    // this spawns in the clone ball in the same position as the original balls spawns point, it also makes the color green 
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
