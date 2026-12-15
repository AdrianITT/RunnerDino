using UnityEngine;

// Zona que el jugador pisa: le cambia la velocidad del mundo y/o el aguante. No mata.
// El objeto NO debe llevar el tag "Obstacle" (ese mata) ni collider sólido.
public class SpeedZone : MonoBehaviour
{
    [SerializeField] private float factor = 0.6f;     // <1 frena, >1 acelera
    [SerializeField] private float duration = 1.5f;
    [SerializeField] private string label = "CEMENTO";
    [SerializeField] private Color hudColor = Color.gray;
    [SerializeField] private bool destroyOnTouch = false;  // Para recogibles como el taco
    [SerializeField] private float aguanteDelta = 0f;      // Taco resta, Dino Pepto suma

    // El spawner lo lee para saber qué tramos traen un Pepto (rescate de aguante)
    public float AguanteDelta => aguanteDelta;

    // El spawner y el validador los leen: lo que ACELERA (piso mojado, taco) acorta el
    // tiempo entre los obstáculos que vienen detrás, y eso hay que tenerlo en cuenta al
    // espaciarlos.
    public float Factor => factor;
    public float Duracion => duration;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Sonido.Tocar(aguanteDelta > 0f ? Sonido.Efecto.Pepto
                   : aguanteDelta < 0f ? Sonido.Efecto.Taco
                   : factor < 1f ? Sonido.Efecto.Charco
                   : Sonido.Efecto.PisoMojado);
        ObstacleSpawner.ApplySpeedFactor(factor, duration, label, hudColor);
        if (aguanteDelta != 0f) Aguante.Sumar(aguanteDelta);
        if (destroyOnTouch) Destroy(gameObject);
    }
}
