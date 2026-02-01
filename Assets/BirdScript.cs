using UnityEngine;
using UnityEngine.InputSystem;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D rb;
    public float flapStrength;
    public Logic logic;

    void Awake()
    {
        logic = FindFirstObjectByType<Logic>();
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // Only allow bird to flap if alive
        if (logic != null && !logic.isBirdAlive)
        {
            return;
        }
        
        if (Keyboard.current.spaceKey.isPressed)
        {
            rb.linearVelocity = Vector2.up * flapStrength;
        }
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Bird collided with: " + collision.gameObject.name);
        
        if (logic != null && logic.isBirdAlive)
        {
            logic.gameOver();
        }
        else if (logic == null)
        {
            Debug.LogError("Logic reference is null in BirdScript!");
        }
    }
}
