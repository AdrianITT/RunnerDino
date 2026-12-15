using UnityEngine;

// Viga colgada de una grúa: entra arriba fuera de pantalla, cae al acercarse
// y queda colgando a la altura de la cabeza (obliga a agacharse).
// Reemplaza a ObstacleMovement: mueve en X a la velocidad del mundo y en Y la caída.
public class HangingBeam : MonoBehaviour
{
    [SerializeField] private float dropAtX = 8f;       // X donde la grúa la suelta
    [SerializeField] private float dropHeight = 5f;    // Cuánto más arriba empieza
    [SerializeField] private float gravity = 35f;
    [SerializeField] private float bounce = 0.3f;      // Rebote del cable al tensarse

    private Rigidbody2D rb;
    private float hangY;    // Altura final: la que puso el spawner
    private float velY;
    private bool dropping;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        hangY = transform.position.y;
        transform.position += Vector3.up * dropHeight;
    }

    void FixedUpdate()
    {
        Vector2 pos = rb.position;
        pos.x -= ObstacleSpawner.Speed * Time.fixedDeltaTime;

        if (!dropping && pos.x <= dropAtX) dropping = true;
        if (dropping)
        {
            velY -= gravity * Time.fixedDeltaTime;
            pos.y += velY * Time.fixedDeltaTime;
            // El cable se tensa: nunca baja de hangY, rebota hacia arriba y se calma
            if (pos.y < hangY)
            {
                pos.y = hangY;
                velY = Mathf.Abs(velY) > 1f ? -velY * bounce : 0f;
            }
        }

        rb.MovePosition(pos);

        if (pos.x < -12f) Destroy(gameObject);
    }
}
