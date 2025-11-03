using UnityEngine;

public class VectorAddition : MonoBehaviour
{
  
    private Vector3 startPosition;

    public bool axisX = false;
    public bool axisY = false;
    public bool axisZ = false;

    public float amplitude = 1f;
    public float frequency = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float Offset = Mathf.Sin(Time.time * frequency) * amplitude;

        if (axisX == true)
        {
            transform.position = startPosition + new Vector3(Offset, 0, 0);
        }
        
        if (axisY == true)
        {
            transform.position = startPosition + new Vector3(0, Offset, 0);

        }
        if (axisZ == true)
        {
            transform.position = startPosition + new Vector3(0, 0, Offset);

        }
    }
}
