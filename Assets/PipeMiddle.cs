using UnityEngine;

public class PipeMiddle : MonoBehaviour
{
    public Logic logic;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = FindFirstObjectByType<Logic>();
        if (logic == null)
        {
            Debug.LogError("Logic script not found! Make sure there's a GameObject with the Logic component in the scene.");
        }
        else
        {
            Debug.Log("Logic found successfully!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger detected with: " + collision.gameObject.name + " (Tag: " + collision.gameObject.tag + ")");
        
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player passed through pipe middle!");
            if (logic != null)
            {
                logic.addScore();
            }
        }
        else
        {
            Debug.LogWarning("Object collided but doesn't have 'Player' tag! Please set the Bird's tag to 'Player' in the Inspector.");
        }
    }
}
