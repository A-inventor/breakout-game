using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatBehaviour : MonoBehaviour
{

    public float speed=5;
    float movementHorizontal;
    
    void start()
    {

    }


    void Update()
    {
        if ((Input.GetKey(KeyCode.LeftArrow) && gameObject.name == "Bat"))
        {
            transform.localPosition += Vector3.left * speed * Time.deltaTime;
        }
        else if ((Input.GetKey(KeyCode.RightArrow) && gameObject.name ==
        "Bat"))
        {
            transform.localPosition += Vector3.right * speed * Time.deltaTime;
        }
    }
}

