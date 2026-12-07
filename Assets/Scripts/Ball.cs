using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Ball : MonoBehaviour
{
   // Defines the variables and their types 
    public float speed;
    public int score = 10;
    public int live = 5;
    private int brickCount;

    // Gets ... from unity and allows it to be edited in the code such as the text and the iamges for the health system
    public TextMeshProUGUI scoreTxt;
    public GameObject[] livesImage;

    public GameObject GameOverPanel;
    public GameObject PausePanel;
    public GameObject IntroPanel;
    public GameObject YouWinPanel;
    public GameObject PowerUpPanel;

    // particle effect system
    public ParticleSystem hitParticles;

    // the lowest the ball can go on the Y axis and its max speed
    public float minY = -5.5f;
    public float maxVelocity = 15f;

    private Rigidbody2D rb;

    //defines all the true and false statements allowing them to be chnaged later on in the code
    bool isGameOver = false;
    bool isPaused = false;

    public bool isGameWon = false;
    public bool isClone = false;
    public bool ExtraLife = false;

    // when the game starts the ball is assigned the ridgetbody and the number of bricks are counted 
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        LevelGenerator generator = FindAnyObjectByType<LevelGenerator>();

        if (generator != null)
        {
            brickCount = generator.size.x * generator.size.y;
        }
    }

    // sets all the panels to false execpt for the introduction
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

    // allows for the panels to appear and disappear 
    //if the intro panel is active then if the user presses esc then the game will start and the panel will disappear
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

            if (score > 400)
            {
                ExtraLife = true;
                live++;
                livesImage[live].SetActive(true);

            }


        }
        

        // if the player is dead and the game over panel is active then they can press R to restart the game 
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
        // health system
        //if the ball is a clone and its position is less than the minimum then the ball will despawn
        if (transform.position.y < minY)
        {
            if (isClone)
            {
                Destroy(gameObject);
                return;
            }
            
            // if the ball isnt a clone and the life is greater than 1 but position is less than minimum then it will take a life off and despawn on of the health icons 
            if (live > 1)
            {
                live--;

                livesImage[live].SetActive(false);

                transform.position = Vector3.zero;
                rb.linearVelocity = Vector2.down * speed;
            }
            else
            //if the lives are greater than 0 then the game is set to gameover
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
    // collision system 
    // since the bricks are in a tag, the detection for them must be compareTag
    // this checks if the ball hit an object with the tag "Brick"
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Brick"))
        {
            ContactPoint2D contact = collision.GetContact(0);
            // displays the partical system when the brick is destroyed 
            ParticleSystem ps = Instantiate(
                hitParticles,
                contact.point,
                Quaternion.identity
            );

            ps.Play();

            Destroy(collision.gameObject);

            //adds 10 to the score and adds it to the scoreTxt.text 
            score += 10;
            scoreTxt.text = score.ToString("00000");
            // counts how many bricks are left and if there are none left then the player wins the game 
            brickCount--;

            Debug.Log("Bricks Remaining: " + brickCount);

            if (brickCount <= 0)
            {
                WinGame();
            }
        }
    }

    public void TimerGameOver()
    {
        if (isGameOver || isGameWon)
        {
            return;
        }

        live = 0;

        if (livesImage.Length > 0)
        {
            for (int i = 0; i < livesImage.Length; i++)
            {
                livesImage[i].SetActive(false);
            }
        }

        GameOver();
    }

    //when the player wins the game a message will go to the console and the win panel will be sent to display and the game will pause 
    void WinGame()
    {
        isGameWon = true;

        Debug.Log("YOU WIN!");

        YouWinPanel.SetActive(true);

        Time.timeScale = 0;
    }

    // if the player loses the gameover panel will display and the game will be paused
    void GameOver()
    {
        isGameOver = true;

        GameOverPanel.SetActive(true);

        Time.timeScale = 0;
    }

    
    // if the player wants to pause the game the they can press the letter P and then the pause panel will display and the game will pause
    void Pause()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            isPaused = true;

            PausePanel.SetActive(true);

            Time.timeScale = 0;
        }
        // if the pause panel is active and the player presses Enter then the game will unpause and not reset
        else if (Input.GetKeyDown(KeyCode.Return) && isPaused)
        {
            isPaused = false;

            PausePanel.SetActive(false);

            Time.timeScale = 1;
        }
    }
}