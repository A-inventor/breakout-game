using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Ball : MonoBehaviour
{
    public float size = 1.0f;
    float speed = 0.2f;
    int score = 10;
    Vector3 direction;
    bool isPlaying = true;
    public float minY = -5.5f;
    public float maxVelocity = 15f;

    Rigidbody2D rb;


    void Start()
    {
        direction = Vector3.down;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (transform.position.y < minY)
        {
            transform.position = Vector3.zero;
            rb.linearVelocity = Vector3.zero;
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
        }
    }

}
