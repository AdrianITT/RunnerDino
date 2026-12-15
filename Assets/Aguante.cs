using UnityEngine;

// Las ganas de ir al baño. Baja sola con el tiempo; si llega a cero, se la hace encima.
// No hace falta ligarla a la velocidad: como la meta es por DISTANCIA (400 m) y esto
// baja por TIEMPO, ir lento ya cuesta aguante por geometría del nivel.
public class Aguante : MonoBehaviour
{
    [SerializeField] private float maxAguante = 100f;
    [SerializeField] private float bajadaPorSegundo = 2f;

    public static float Actual { get; private set; }
    public static float Maximo { get; private set; }
    public static bool SeLaHizo { get; private set; }

    public static float Fraccion => Maximo <= 0f ? 0f : Actual / Maximo;

    // Lo pone el spawner al aplicar el nivel. Va aparte de bajadaPorSegundo para que la
    // base siga siendo una sola (D4): subir la dificultad general es cambiar la base, y
    // los 15 niveles se mueven juntos conservando sus diferencias.
    // No se resetea en Start a propósito: el orden de los Start no está garantizado y el
    // spawner podría haberlo puesto ya.
    public static float Multiplicador { get; set; } = 1f;

    // Tacos, Dino Pepto, lo que sea que toque la barra
    public static void Sumar(float delta)
    {
        if (SeLaHizo) return;
        Actual = Mathf.Clamp(Actual + delta, 0f, Maximo);
    }

    void Start()
    {
        // Los static sobreviven al recargar la escena: hay que limpiarlos a mano.
        // Sin esto reinicias con la barra en cero y pierdes al instante.
        Maximo = maxAguante;
        Actual = maxAguante;
        SeLaHizo = false;
    }

    void Update()
    {
        if (SeLaHizo) return;

        Actual -= bajadaPorSegundo * Multiplicador * Time.deltaTime;
        if (Actual <= 0f)
        {
            Actual = 0f;
            SeLaHizo = true;
        }
    }
}
