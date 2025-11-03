using UnityEngine;

public class VectorSum : MonoBehaviour
{
    public GameObject cubePosition1;
    public GameObject cubePosition2;

    private Vector3 startPosition;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;

        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = startPosition + cubePosition1.transform.position + cubePosition2.transform.position;
    }
}
