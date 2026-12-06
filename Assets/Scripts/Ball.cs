
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Ball : MonoBehaviour
{
    public float speed = 0.005f;
    public int score = 10;
    public int live = 5;

    public TextMeshProUGUI scoreTxt;
    public GameObject[] livesImage;
    public GameObject GameOverPanel;
    public GameObject PausePanel;
    public bool isClone = false;

    Vector3 direction;

    public float minY = -5.5f;
    public float maxVelocity = 15f;

    Rigidbody2D rb;

     bool isGameOver = false;
    bool isPaused = false;



    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Time.timeScale = 1;

        direction = Vector3.down;
        rb.linearVelocity = Vector2.down * 6.7f;

        GameOverPanel.SetActive(false);
        PausePanel.SetActive(false);

        
    }

    void Update()
    {

        if (live <= 0 && GameOverPanel.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Time.timeScale = 1;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }


        if (isGameOver)
        {
            return;
        }

        Pause();

        if (isPaused)
        {
            return;
        }

        if (transform.position.y < minY)
        {
            if (isClone)
            {
                Destroy(gameObject);
                return;
            }

            if (live > 1)
            {
                live--;

                livesImage[live].SetActive(false);

                transform.position = Vector3.zero;
                rb.linearVelocity = Vector2.down * speed;
            }
            else
            {
                live = 0;

                if (livesImage.Length > 0)
                {
                    livesImage[0].SetActive(false);
                }

                GameOver();
            
        
    }
        }

        if (rb.linearVelocity.magnitude > maxVelocity)
        {
            rb.linearVelocity = Vector2.ClampMagnitude(
                rb.linearVelocity,
                maxVelocity
            );
        }
    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Brick"))
        {
            Destroy(collision.gameObject);

            score += 10;

            scoreTxt.text = score.ToString("00000");

            
        }
    }

    void GameOver()
    {
        isGameOver = true;

        GameOverPanel.SetActive(true);

        Time.timeScale = 0;


    }

    void Pause()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isPaused = true;

            PausePanel.SetActive(true);

            Time.timeScale = 0;
        }
        else if (Input.GetKeyDown(KeyCode.Return) && isPaused)
        {
            isPaused = false;

            PausePanel.SetActive(false);

            Time.timeScale = 1;
        }
    }
}
