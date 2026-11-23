using UnityEditor.Experimental.GraphView;
using UnityEngine;
using TMPro;

public class Ball : MonoBehaviour
{
    public float size = 1.0f;
    public float speed = 0.2f;
    int score = 10;
    int live = 5;

    public TextMeshProUGUI scoreTxt;
    public GameObject[] livesImage; 
    Vector3 direction;
    bool isPlaying = true;
    public float minY = -5.5f;
    public float maxVelocity = 15f;

    bool powerUP = false; 
    

    Rigidbody2D rb;


    void Start()
    {
        direction = Vector3.down;
        rb.linearVelocity = Vector2.down*6.7f;

    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (transform.position.y < minY)
        {

            if(live <= -1)
            {
                GameOver();
            }
            else
            {
                transform.position = Vector3.zero;
                rb.linearVelocity = Vector2.down*6.7f;
                live--;
                livesImage[live].SetActive(false);
            }

            
        }
        if (rb.linearVelocity.magnitude > maxVelocity)
        {
            rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxVelocity); 
        }


    }


   private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Brick"))
        {
            Destroy(collision.gameObject);
            score += 10;
            scoreTxt.text = score.ToString("00000");
        }
    }

    void Pause()
    {
        if (score >= 200) ;
        {
            powerUP = true;
            Debug.Log("test");
        }
    }

    void GameOver()
    {
        Debug.Log("GameOver");
    }

}
