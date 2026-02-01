using UnityEngine;

public class PipeMove : MonoBehaviour
{

    public float moveSpeed = 8f;
    public float dead = -45f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        transform.position += Vector3.left * moveSpeed * Time.deltaTime;
        if (transform.position.x< dead)
        {
            Destroy(gameObject);  
        }

    }
}
