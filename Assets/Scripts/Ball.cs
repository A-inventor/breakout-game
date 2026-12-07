
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Ball : MonoBehaviour
{
    
    // each of these defines the variable allowing it to be used later in the code
    public float speed;
    public int score = 10;
    public int live = 5;


    // these refernce aspects used in unity like the images and text allowing it to be changed in the code
    public TextMeshProUGUI scoreTxt;
    public GameObject[] livesImage;
    public GameObject GameOverPanel;
    public GameObject PausePanel;
    public GameObject IntroPanel;
    public ParticleSystem hitParticles;



    Vector3 direction;

    public float minY = -5.5f;
    public float maxVelocity = 15f;

    Rigidbody2D rb;

    // sets all my true or false values to false so later on they can be changed
    bool isGameOver = false;
    bool isPaused = false;
    public bool isClone = false;


    
    
    // when the code starts the  
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Time.timeScale = 1;

        direction = Vector3.down;
        rb.linearVelocity = Vector2.down * speed;

        GameOverPanel.SetActive(false);
        PausePanel.SetActive(false);
        IntroPanel.SetActive(true);
       
        


    }

    // this checks if the live is less than 0 if it is then it will reset the level by pressing "R"
    void Update()
    {

        if (IntroPanel.activeSelf)
        {
            Time.timeScale = 0;
            if (Input.GetKeyDown(KeyCode.E))
            {
                Time.timeScale = 1;
                IntroPanel.SetActive(false);
            }
        }
    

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

        // this destroys the clone ball if it goes below minY
        if (transform.position.y < minY)
        {
            if (isClone)
            {
                Destroy(gameObject);
                return;
            }

            // this 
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


            ContactPoint2D contact = collision.GetContact(0);
            ParticleSystem ps = Instantiate(hitParticles, contact.point,
            Quaternion.identity);
            ps.Play();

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
