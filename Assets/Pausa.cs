using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

// Menú de pausa de la partida. Botón "II" arriba a la derecha (y Escape / P / "atrás" de
// Android). Al continuar hay una cuenta 3-2-1: volver de golpe a toda velocidad con un
// obstáculo encima sería una muerte que el jugador no pudo evitar.
// En el móvil se pausa sola si la app pasa a segundo plano (una llamada, otra app).
// La interfaz se arma en código con UICartoon, como Opciones e Intro.
public class Pausa : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_FontAsset fuente;
    [SerializeField] private Material materialContorno;
    [SerializeField] private Sprite spritePanel;
    [SerializeField] private Sprite spriteBorde;

    // El jugador lo consulta para no saltar ni agacharse con el juego parado (el tiempo
    // está a 0, pero Update sigue corriendo y el toque quedaría guardado para luego).
    // Es static y sobrevive a las recargas: se limpia en Awake.
    public static bool Activa { get; private set; }

    private RectTransform pantalla;
    private GameObject boton;
    private TextMeshProUGUI cuenta;
    private Coroutine contando;

    void Awake()
    {
        Activa = false;
        Construir();
    }

    private bool EnPartida =>
        !SelectorNiveles.MenuAbierto && gameManager != null && !gameManager.Terminada;

    void Update()
    {
        // El botón solo existe mientras se juega
        bool verBoton = EnPartida && !Activa;
        if (boton.activeSelf != verBoton) boton.SetActive(verBoton);

        var kb = Keyboard.current;
        if (kb != null && (kb.escapeKey.wasPressedThisFrame || kb.pKey.wasPressedThisFrame))
        {
            if (pantalla.gameObject.activeSelf) Continuar();
            else Pausar();
        }
    }

    // Segundo plano en el móvil
    void OnApplicationPause(bool enPausa)
    {
        if (enPausa) Pausar();
    }

    public void Pausar()
    {
        if (!EnPartida || pantalla.gameObject.activeSelf) return;
        if (contando != null) { StopCoroutine(contando); contando = null; cuenta.gameObject.SetActive(false); }
        Activa = true;
        Time.timeScale = 0f;
        transform.SetAsLastSibling();
        pantalla.gameObject.SetActive(true);
    }

    private void Continuar()
    {
        if (!pantalla.gameObject.activeSelf) return;
        pantalla.gameObject.SetActive(false);
        contando = StartCoroutine(CuentaAtras());
    }

    private IEnumerator CuentaAtras()
    {
        cuenta.gameObject.SetActive(true);
        for (int n = 3; n >= 1; n--)
        {
            cuenta.text = n.ToString();
            float t0 = Time.unscaledTime;
            while (Time.unscaledTime - t0 < 0.5f)
            {
                // Pequeño latido en cada número para que se lea como cuenta y no como texto
                float p = (Time.unscaledTime - t0) / 0.5f;
                cuenta.transform.localScale = Vector3.one * Mathf.Lerp(1.35f, 1f, p);
                yield return null;
            }
        }
        cuenta.gameObject.SetActive(false);
        contando = null;
        Activa = false;
        // Si se pausó durante un paso del tutorial, se vuelve a ese paso congelado
        Time.timeScale = Tutorial.Congelado ? 0f : 1f;
    }

    private void Reiniciar()
    {
        Activa = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);   // la selección se mantiene
    }

    private void Niveles()
    {
        Activa = false;
        SelectorNiveles.VolverAlMenu();
    }

    private void Construir()
    {
        var raiz = (RectTransform)transform;
        UICartoon.Estirar(raiz);

        // Botón "II": arriba a la derecha, por encima del cronómetro
        var b = UICartoon.Boton(raiz, "BotonPausa", spritePanel, spriteBorde, UICartoon.AmarilloObra, out var caraB);
        var rtB = (RectTransform)b.transform;
        rtB.anchorMin = rtB.anchorMax = rtB.pivot = new Vector2(1f, 1f);
        rtB.sizeDelta = new Vector2(96f, 76f);
        rtB.anchoredPosition = new Vector2(-28f, -12f);
        UICartoon.Texto(caraB, "Texto", "II", 46f, UICartoon.MarronBorde, fuente);
        b.onClick.AddListener(Pausar);
        boton = b.gameObject;

        // Panel de pausa
        pantalla = UICartoon.Rect("Pantalla", raiz);
        UICartoon.Estirar(pantalla);
        var velo = pantalla.gameObject.AddComponent<Image>();
        var c = UICartoon.MarronBorde; c.a = 0.7f;
        velo.color = c;

        UICartoon.Cartel(pantalla, "Cartel", spritePanel, spriteBorde, UICartoon.CremaCartel, out var cartel);
        Zona(cartel, 0.18f, 0.84f, 0.33f, 0.67f);
        var titulo = UICartoon.Texto(cartel, "Titulo", "PAUSA", 80f, UICartoon.AmarilloObra, fuente, true, materialContorno);
        Zona((RectTransform)titulo.transform, 0.76f, 0.96f);

        BotonPanel(cartel, "CONTINUAR", UICartoon.VerdeAbierto, 0.50f, Continuar);
        BotonPanel(cartel, "REINICIAR", UICartoon.NaranjaObra, 0.28f, Reiniciar);
        BotonPanel(cartel, "NIVELES", UICartoon.ConcretoClaro, 0.06f, Niveles);
        pantalla.gameObject.SetActive(false);

        // Cuenta atrás al continuar
        cuenta = UICartoon.Texto(raiz, "Cuenta", "", 220f, UICartoon.AmarilloObra, fuente, true, materialContorno);
        var rtC = (RectTransform)cuenta.transform;
        rtC.anchorMin = rtC.anchorMax = new Vector2(0.5f, 0.55f);
        rtC.sizeDelta = new Vector2(400f, 300f);
        cuenta.gameObject.SetActive(false);
    }

    private void BotonPanel(RectTransform padre, string texto, Color color, float y, UnityEngine.Events.UnityAction accion)
    {
        var b = UICartoon.Boton(padre, texto, spritePanel, spriteBorde, color, out var cara);
        Zona((RectTransform)b.transform, y, y + 0.17f, 0.15f, 0.85f);
        UICartoon.Texto(cara, "Texto", texto, 50f, UICartoon.CremaCartel, fuente, true, materialContorno);
        b.onClick.AddListener(accion);
    }

    private static void Zona(RectTransform rt, float yMin, float yMax, float xMin = 0f, float xMax = 1f)
    {
        rt.anchorMin = new Vector2(xMin, yMin);
        rt.anchorMax = new Vector2(xMax, yMax);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
