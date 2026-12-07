using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public float time;
    public TextMeshProUGUI timerText;

    public Ball ball;

    private bool timerExpired = false;

    
    // makes time deltaTime and then checks if the time is over 70 then it sets the game to gameOver and TimerGameOver (sameThING)
    void Update()
    {
        if (timerExpired)
        {
            return;
        }

        time += Time.deltaTime;

        timerText.text = Mathf.Floor(time).ToString();

        if (time >= 70f)
        {
            timerExpired = true;

            ball.TimerGameOver();
        }
    }
}   