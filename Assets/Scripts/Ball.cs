using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Ball : MonoBehaviour
{
    public float speed;
    public int score = 10;
    public int live = 5;

    private int brickCount;

    public TextMeshProUGUI scoreTxt;
    public GameObject[] livesImage;

    public GameObject GameOverPanel;
    public GameObject PausePanel;
    public GameObject IntroPanel;
    public GameObject YouWinPanel;
    public GameObject PowerUpPanel;

    public ParticleSystem hitParticles;

    public float minY = -5.5f;
    public float maxVelocity = 15f;

    private Rigidbody2D rb;

    bool isGameOver = false;
    bool isPaused = false;

    public bool isGameWon = false;
    public bool isClone = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        LevelGenerator generator = FindAnyObjectByType<LevelGenerator>();

        if (generator != null)
        {
            brickCount = generator.size.x * generator.size.y;
            Debug.Log("Starting Bricks: " + brickCount);
        }
    }

    void Start()
    {
        Time.timeScale = 1;

        rb.linearVelocity = Vector2.down * speed;

        GameOverPanel.SetActive(false);
        PausePanel.SetActive(false);
        IntroPanel.SetActive(true);
        YouWinPanel.SetActive(false);

        if (PowerUpPanel != null)
        {
            PowerUpPanel.SetActive(false);
        }
    }

    void Update()
    {
        if (IntroPanel.activeSelf)
        {
            Time.timeScale = 0;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Time.timeScale = 1;
                IntroPanel.SetActive(false);
            }

            return;
        }

        if (live <= 0 && GameOverPanel.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Time.timeScale = 1;
                SceneManager.LoadScene(
                    SceneManager.GetActiveScene().buildIndex
                );
            }
        }

        if (isGameOver || isGameWon)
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
            rb.linearVelocity =
                Vector2.ClampMagnitude(rb.linearVelocity, maxVelocity);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Brick"))
        {
            ContactPoint2D contact = collision.GetContact(0);

            ParticleSystem ps = Instantiate(
                hitParticles,
                contact.point,
                Quaternion.identity
            );

            ps.Play();

            Destroy(collision.gameObject);

            score += 10;
            scoreTxt.text = score.ToString("00000");

            brickCount--;

            Debug.Log("Bricks Remaining: " + brickCount);

            if (brickCount <= 0)
            {
                WinGame();
            }
        }
    }

    void WinGame()
    {
        isGameWon = true;

        Debug.Log("YOU WIN!");

        YouWinPanel.SetActive(true);

        Time.timeScale = 0;
    }

    void GameOver()
    {
        isGameOver = true;

        GameOverPanel.SetActive(true);

        Time.timeScale = 0;
    }

    void Pause()
    {
        if (Input.GetKeyDown(KeyCode.P))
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