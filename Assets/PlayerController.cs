using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Vector3 starpos;
    public Transform playerPointer;
    private Vector3 enemyDir;
    public Transform enemy;
    public float playerDotEnemyDir;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        starpos = transform.position;

        playerPointer.position = starpos + Vector3.forward;


        
    }

    // Update is called once per frame
    void Update()
    {
        
        enemyDir = enemy.position - transform.position;


        if (Input.GetKeyDown(KeyCode.W))
        {
            transform.position = starpos += new Vector3(0, 0, 1);
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            transform.position = starpos += new Vector3(0, 0, -1);
        }

       playerDotEnemyDir = Vector3.Dot(Vector3.forward, Vector3.Normalize(enemyDir));


    }
}
