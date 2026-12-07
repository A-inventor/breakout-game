using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
public class LevelGenerator : MonoBehaviour
{
    
    public Vector2Int size;
    public Vector2 offset;
    public GameObject brickPrefab;
 
    public Gradient gradient;
    

    // creates an array of bricks using the Prefab in unity 
    private void Awake()
    {
        for (int i = 0; i < size.x; i++)
        {
            for (int j = 0; j < size.y; j++)
            {
                GameObject newBrick = Instantiate(brickPrefab, transform);
                newBrick.transform.position = transform.position + new Vector3((float)((size.x - 1) * .5f - i) * offset.x, j * offset.y, 0);
                // this allows for the bricks to have differnt colors going up the array
                newBrick.GetComponent<SpriteRenderer>().color = gradient.Evaluate((float)j / (size.y - 1));
            }
        }
    }

    void Start()
    {

    }

    void Update()
    {
        
    }

    
}



