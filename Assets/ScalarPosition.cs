using UnityEngine;

public class Scaler : MonoBehaviour
{
    public float step = 0;
    public float scalar = 1;
    private Vector3 starPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        starPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        

        if (Input.GetKeyDown(KeyCode.W))
        {
            scalar += step;
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            scalar -= step;
            
        }

        transform.position = starPos * scalar;
    }

    
}