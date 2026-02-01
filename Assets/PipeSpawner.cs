using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 2f;
    private float timer = 0f;
    public float offset = 6f;
    // Start is cal9led once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(timer< spawnRate)
        {
            timer += Time.deltaTime;
            return;
        }

        else
        {
            timer = 0f;
            spawn();

        }

        void spawn()
        {
            float lowestPoint = transform.position.y - offset;
            float highestPoint = transform.position.y + offset;
            Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0 ), Quaternion.identity);
        }
        

    }
}
