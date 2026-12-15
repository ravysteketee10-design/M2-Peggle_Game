using UnityEngine;

public class WallWalking : MonoBehaviour
{


    Vector2 lastposition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x > -18.5 && transform.position.y > -7 && transform.position.x < 18 && transform.position.y < 11.5) 
        {
            transform.position = lastposition;
        }
        lastposition = transform.position;
    }
}
