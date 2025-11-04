using UnityEngine;

public class wrap_around : MonoBehaviour
{
    public float MinX = -16f;
    public float MaxX = 16f;
    public float MinY = -10f;
    public float MaxY = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // check if we hit the top
        if (transform.position.y > MaxY)
        {
            transform.position = new Vector2(transform.position.x, MinY);
        }
        // check if we hit the bottom
        if (transform.position.y < MinY)
        {
            transform.position = new Vector2(transform.position.x, MaxY);
        }
        // check if we hit the left
        if (transform.position.x < MinX)
        {
            transform.position = new Vector2(MaxX, transform.position.y);
        }
                // check if we hit the left
        if (transform.position.x > MaxX)
        {
            transform.position = new Vector2(MinX, transform.position.y);
        }
    }
}
