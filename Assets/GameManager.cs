using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private ObstacleSpawner spawner;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private TextMeshProUGUI modifierText; // Aviso de cemento / piso mojado
    [SerializeField] private Image aguanteFill;            // Barra de ganas de ir al baño
    [SerializeField] private TextMeshProUGUI timeText;     // Cronómetro y récord
    [SerializeField] private Button botonOtraVez;          // Final de partida: reintentar
    [SerializeField] private Button botonMenu;             // Final de partida: ir al selector
    [SerializeField] private GameObject panelFinal;        // Cartel detras del texto de final
    [SerializeField] private PantallaHistoria historia;    // Remate del nivel al ganar

    // El nivel activo lo manda el spawner. Si no hay ninguno asignado se usa el 1, para
    // que el juego siga funcionando como una sola pista.
    private int NivelNumero => (spawner != null && spawner.Nivel != null) ? spawner.Nivel.numero : 1;
    private NivelData NivelActual => spawner != null ? spawner.Nivel : null;

    private static readonly Color Verde = new Color(0.30f, 0.80f, 0.35f);
    private static readonly Color Ambar = new Color(0.95f, 0.72f, 0.15f);
    private static readonly Color Rojo  = new Color(0.90f, 0.25f, 0.20f);

    private bool ended = false;

    // La pausa lo consulta: no se pausa una partida que ya acabó
    public bool Terminada => ended;
    private bool tripaSono;
    private float elapsed;

    void Start()
    {
        // Si el menú está abierto, el mundo se queda quieto: lo congela el selector y
        // aquí no hay que descongelarlo, o la partida empezaría por detrás del menú.
        if (!SelectorNiveles.MenuAbierto) Time.timeScale = 1f;
        elapsed = 0f;
        if (gameOverText != null) gameOverText.gameObject.SetActive(false);
        if (panelFinal != null) panelFinal.SetActive(false);
        if (modifierText != null) modifierText.text = "";

        // En infinito la barra no juega: se esconde entera (el marco también, no solo el
        // relleno), subiendo hasta el hijo directo del Canvas
        if (Infinito && aguanteFill != null)
        {
            var t = aguanteFill.transform;
            while (t.parent != null && t.parent.GetComponent<Canvas>() == null) t = t.parent;
            t.gameObject.SetActive(false);
        }

        if (botonOtraVez != null)
        {
            botonOtraVez.gameObject.SetActive(false);
            botonOtraVez.onClick.AddListener(OtraVez);
            botonOtraVez.onClick.AddListener(() => Sonido.Tocar(Sonido.Efecto.Boton));
        }
        if (botonMenu != null)
        {
            botonMenu.gameObject.SetActive(false);
            botonMenu.onClick.AddListener(SelectorNiveles.VolverAlMenu);
            botonMenu.onClick.AddListener(() => Sonido.Tocar(Sonido.Efecto.Boton));
        }
    }

    // Reintentar el MISMO nivel: la selección se mantiene, así que recargar basta
    private void OtraVez()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void Update()
    {
        if (playerController == null) return;
        if (SelectorNiveles.MenuAbierto) return;   // se está eligiendo nivel

        if (!ended)
        {
            // La escena de la grúa no cuenta para el cronómetro: no es culpa del jugador
            // y las estrellas RÁPIDO se calculan sin ella
            if (!Escenario.GruaActiva) elapsed += Time.deltaTime;

            if (scoreText != null && spawner != null)
                scoreText.text = Infinito
                    ? Mathf.FloorToInt(spawner.Recorrido) + " m"
                    : "Baño: " + Mathf.CeilToInt(spawner.RemainingDistance) + " m";

            UpdateModifier();
            UpdateAguante();
            UpdateTiempo();

            if (playerController.HasWon())
                Ganar();
            else if (!playerController.IsAlive())
            {
                if (Infinito) FinInfinito();
                else EndGame("¡GAME OVER!\nChocaste camino al baño...");
            }
            else if (Aguante.SeLaHizo)
            {
                Sonido.Tocar(Sonido.Efecto.SeLaHizo);
                EndGame("¡TE LA HICISTE ENCIMA!\nNo aguantaste hasta el baño...");
            }
            return;
        }

        // Con botones en pantalla, tocar en cualquier parte reiniciaría a la vez que el
        // botón: el toque global queda solo como salida si la escena no los tiene.
        if (botonOtraVez != null || botonMenu != null) return;

        bool restart = (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) ||
                       (Pointer.current != null && Pointer.current.press.wasPressedThisFrame);
        if (restart)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void UpdateAguante()
    {
        if (aguanteFill == null) return;

        float f = Aguante.Fraccion;
        aguanteFill.fillAmount = f;

        // La tripa ruge al cruzar el 25 % hacia abajo, no en cada frame por debajo: si el
        // Pepto la sube y vuelve a bajar, vuelve a rugir
        bool baja = f < 0.25f;
        if (baja && !tripaSono) Sonido.Tocar(Sonido.Efecto.Tripa);
        tripaSono = baja;
        // Verde -> ámbar -> rojo, para que el apuro se vea sin tener que leer números
        aguanteFill.color = f > 0.5f
            ? Color.Lerp(Ambar, Verde, (f - 0.5f) * 2f)
            : Color.Lerp(Rojo, Ambar, f * 2f);
    }

    private bool Infinito => spawner != null && spawner.Infinito;

    // En infinito no hay victoria: chocar ES el final, y la marca es la distancia
    private void FinInfinito()
    {
        float metros = spawner.Recorrido;
        float antes = Progreso.MejorDistancia;
        bool nuevo = Progreso.GuardarDistancia(metros);
        EndGame("¡GAME OVER!\nRecorriste " + Mathf.FloorToInt(metros) + " m"
              + (nuevo ? "\n¡NUEVO RÉCORD!" : "\nRécord " + Mathf.FloorToInt(antes) + " m"));
    }

    private void UpdateTiempo()
    {
        if (timeText == null) return;

        if (Infinito)
        {
            float mejor = Progreso.MejorDistancia;
            timeText.text = mejor > 0f ? "Récord " + Mathf.FloorToInt(mejor) + " m" : "";
            return;
        }

        float record = Progreso.MejorTiempo(NivelNumero);
        timeText.text = elapsed.ToString("0.0") + " s"
                      + (record > 0f ? "\nRécord " + record.ToString("0.0") + " s" : "");
    }

    // El récord solo cuenta si ganas: no hay marca de una partida perdida
    private void Ganar()
    {
        Sonido.Tocar(Sonido.Efecto.Victoria);
        float record = Progreso.MejorTiempo(NivelNumero);
        bool nuevo = Progreso.GuardarVictoria(NivelNumero, elapsed);
        // La barra se lee al tocar el baño: es la que cuenta para la estrella AGUANTE
        float barra = Aguante.Fraccion;
        bool rapido = Progreso.EsRapido(NivelActual, elapsed);
        bool aguanto = Progreso.Aguanto(NivelActual, barra);
        int estrellas = Progreso.Estrellas(NivelActual, elapsed, barra);
        Progreso.GuardarEstrellas(NivelActual, estrellas);

        // Ganar enseña el remate de la historia. Si la escena no tiene la pantalla
        // (o se juega sin nivel), cae al cartel de siempre para no quedarse encallado.
        if (historia != null && NivelActual != null)
        {
            ended = true;
            Time.timeScale = 0f;
            historia.Mostrar(NivelActual, elapsed, nuevo, rapido, aguanto);
            return;
        }

        // Sin glifos ★: la fuente no los trae y salían cajas vacías
        EndGame("¡LLEGASTE AL BAÑO!\nQué alivio...\n"
              + elapsed.ToString("0.0") + " s   " + estrellas + "/3 estrellas"
              + (nuevo ? "\n¡NUEVO RÉCORD!" : "\nRécord " + record.ToString("0.0") + " s"));
    }

    // Sin esto, que el mundo se frene o se acelere se siente a bug y no a mecánica
    private void UpdateModifier()
    {
        if (modifierText == null) return;

        if (ObstacleSpawner.FactorRemaining <= 0f)
        {
            if (modifierText.text.Length > 0) modifierText.text = "";
            return;
        }

        modifierText.color = ObstacleSpawner.FactorColor;
        modifierText.text = ObstacleSpawner.FactorLabel + "  " +
                            ObstacleSpawner.FactorRemaining.ToString("0.0") + "s";
    }

    private void EndGame(string message)
    {
        ended = true;
        Time.timeScale = 0f; // Congela el mundo

        // Sin cartel detras, el texto flotaba sobre el fondo cargado y el dino muerto
        // lo tapaba. El panel va antes en la jerarquia, asi se dibuja debajo del texto.
        if (panelFinal != null) panelFinal.SetActive(true);

        bool hayBotones = botonOtraVez != null || botonMenu != null;
        if (botonOtraVez != null) botonOtraVez.gameObject.SetActive(true);
        if (botonMenu != null) botonMenu.gameObject.SetActive(true);

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
            // Sin botones se mantiene el toque en cualquier parte, para no quedarse
            // encallado si la escena no los tiene puestos
            gameOverText.text = message + (hayBotones ? "" : "\n\nToca para reiniciar");
        }
    }
}
