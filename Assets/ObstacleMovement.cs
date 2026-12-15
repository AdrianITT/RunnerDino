using UnityEngine;

// Mueve el objeto a la velocidad del mundo (obstáculos y baño)
public class ObstacleMovement : MonoBehaviour
{
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        rb.linearVelocity = Vector2.left * ObstacleSpawner.Speed;

        // Destruir si salió de pantalla
        if (transform.position.x < -12f)
            Destroy(gameObject);
    }
}
