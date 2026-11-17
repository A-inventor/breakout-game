using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Death : MonoBehaviour
{
    bool isPlaying = true;

    void OnCollisionEnter2D(Collision2D collision)
    { 
        if (collision.gameObject.name == "Death")
        {
            isPlaying = false;
            Debug.Log("dead");
        }
    }
}
