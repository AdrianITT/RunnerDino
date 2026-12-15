using UnityEngine;

// Bola de cemento que suelta la revolvedora: rueda hacia el jugador MÁS RÁPIDO
// que el mundo, así que el salto hay que hacerlo antes de lo que dice el instinto.
// El collider es un círculo a propósito: girar no le cambia la forma.
public class RollingBall : MonoBehaviour
{
    [SerializeField] private float speedMultiplier = 1.5f;
    [SerializeField] private float spinSpeed = 320f;

    // El spawner lo necesita para colocarla por tiempo de LLEGADA y no por posicion:
    // puesta por posicion adelantaba a lo que tenia delante en el mismo tramo.
    public float SpeedMultiplier => speedMultiplier;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        rb.linearVelocity = Vector2.left * ObstacleSpawner.Speed * speedMultiplier;
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);

        if (transform.position.x < -12f) Destroy(gameObject);
    }
}
