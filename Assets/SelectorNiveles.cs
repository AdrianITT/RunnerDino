using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// Pantalla de inicio y selector de niveles. No es una escena aparte: es un panel en la
// misma escena, porque una segunda escena duplicaría cámara y canvas y es exactamente lo
// que la decisión D1 quería evitar.
//
// El ciclo es: menú -> (elige) recarga la escena -> juega -> resultado -> menú.
// Elegir recarga en vez de reconfigurar el spawner en caliente, así el spawner lee el
// nivel en su propio Start y no hay un orden de arranque que cuadrar.
//
// El estilo de los carteles sale de UICartoon y de la skill `interfaz-cartoon`.
public class SelectorNiveles : MonoBehaviour
{
    [SerializeField] private NivelData[] niveles;
    [SerializeField] private RectTransform panel;
    [SerializeField] private RectTransform rejilla;    // contenedor de los carteles
    [SerializeField] private TMP_FontAsset fuente;
    [SerializeField] private Material materialContorno; // contorno marron compartido
    [SerializeField] private Sprite spritePanel;       // redondeado, relleno
    [SerializeField] private Sprite spriteBorde;       // redondeado, solo contorno
    [SerializeField] private Sprite spriteEstrella;    // dibujada: la fuente no trae ★
    [SerializeField] private Sprite spriteEstrellaHueca;
    [SerializeField] private Sprite spriteCandado;
    [SerializeField] private Intro intro;              // viñetas antes del nivel 1
    [SerializeField] private NivelData infinito;       // modo sin baño, siempre abierto
    [SerializeField] private Opciones opciones;        // volumen y borrar progreso

    // Lo leen GameManager (para no arrancar el reloj) y cualquiera que necesite saber
    // si el juego está esperando al jugador. Se fija en Awake, antes de cualquier Start.
    public static bool MenuAbierto { get; private set; }

    void Awake()
    {
        MenuAbierto = NivelElegido.Actual == null;
    }

    void Start()
    {
        if (panel != null) panel.gameObject.SetActive(MenuAbierto);
        if (!MenuAbierto) return;

        Time.timeScale = 0f;         // el mundo no corre mientras se elige
        Construir();
        BotonHistoria();
        BotonInfinito();
        BotonOpciones();
    }

    // En el hueco entre el emblema y el dino de la columna izquierda
    private void BotonOpciones()
    {
        if (opciones == null || panel == null) return;
        var btn = UICartoon.Boton(panel, "BotonOpciones", spritePanel, spriteBorde,
                                  UICartoon.ConcretoClaro, out var cara);
        var rt = (RectTransform)btn.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.115f, 0.505f);
        rt.sizeDelta = new Vector2(250f, 78f);
        rt.localRotation = Quaternion.Euler(0f, 0f, 2f);
        UICartoon.Texto(cara, "Texto", "OPCIONES", 38f, UICartoon.CremaCartel, fuente,
                        true, materialContorno);
        btn.onClick.AddListener(opciones.Abrir);
    }

    // El modo infinito va aparte de la rejilla: no es un nivel de la campaña, no tiene
    // estrellas ni candado. Siempre abierto, como el dino del navegador.
    private void BotonInfinito()
    {
        if (infinito == null || panel == null) return;
        var btn = UICartoon.Boton(panel, "BotonInfinito", spritePanel, spriteBorde,
                                  UICartoon.VerdeAbierto, out var cara);
        var rt = (RectTransform)btn.transform;
        rt.anchorMin = new Vector2(0.245f, 0.80f);
        rt.anchorMax = new Vector2(0.405f, 0.95f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localRotation = Quaternion.Euler(0f, 0f, 3f);

        var titulo = UICartoon.Texto(cara, "Texto", "INFINITO", 44f, UICartoon.CremaCartel, fuente,
                                     true, materialContorno);
        var rtT = (RectTransform)titulo.transform;
        rtT.anchorMin = new Vector2(0f, 0.38f);
        rtT.offsetMin = Vector2.zero; rtT.offsetMax = Vector2.zero;

        float mejor = Progreso.MejorDistancia;
        var pie = UICartoon.Texto(cara, "Record", mejor > 0f ? "Récord " + Mathf.FloorToInt(mejor) + " m" : "¿Hasta dónde llegas?",
                                  26f, UICartoon.CremaCartel, fuente);
        var rtP = (RectTransform)pie.transform;
        rtP.anchorMax = new Vector2(1f, 0.42f);
        rtP.offsetMin = new Vector2(8f, 6f); rtP.offsetMax = new Vector2(-8f, 0f);

        btn.onClick.AddListener(() => Arrancar(infinito));
    }

    // Para volver a ver la intro cuando se quiera. Se crea una vez: Construir() solo
    // rehace la rejilla.
    private void BotonHistoria()
    {
        if (intro == null || panel == null) return;
        var btn = UICartoon.Boton(panel, "BotonHistoria", spritePanel, spriteBorde,
                                  UICartoon.NaranjaObra, out var cara);
        var rt = (RectTransform)btn.transform;
        rt.anchorMin = new Vector2(0.835f, 0.855f);
        rt.anchorMax = new Vector2(0.965f, 0.945f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localRotation = Quaternion.Euler(0f, 0f, -3f);
        UICartoon.Texto(cara, "Texto", "HISTORIA", 40f, UICartoon.CremaCartel, fuente,
                        true, materialContorno);
        btn.onClick.AddListener(() => intro.Reproducir(null));
    }

    // El nivel que va después de este, o null si es el último. Por número y no por
    // posición en la lista, para que un hueco o un desorden en el array no salte niveles.
    public NivelData Siguiente(NivelData actual)
    {
        if (actual == null || niveles == null) return null;
        foreach (var n in niveles)
            if (n != null && n.numero == actual.numero + 1) return n;
        return null;
    }

    // Público para poder rehacer la rejilla cuando cambia el progreso (volver de un
    // nivel con una estrella nueva) sin recargar la escena entera.
    public void Refrescar() => Construir();

    private void Construir()
    {
        if (rejilla == null || niveles == null) return;

        for (int i = rejilla.childCount - 1; i >= 0; i--)
            Destroy(rejilla.GetChild(i).gameObject);

        // La rejilla se adapta al número de niveles. Con 15 son 5 columnas; mientras haya
        // pocos, se centran, porque 1 cartel arriba a la izquierda de una cuadrícula de 15
        // huecos parece que algo falló.
        int cuantos = 0;
        foreach (var n in niveles) if (n != null) cuantos++;
        var grid = rejilla.GetComponent<GridLayoutGroup>();
        if (grid != null)
        {
            grid.constraintCount = Mathf.Clamp(cuantos, 1, 5);
            grid.childAlignment = cuantos <= 5 ? TextAnchor.MiddleCenter : TextAnchor.UpperCenter;
        }

        int indice = 0;
        foreach (var n in niveles)
        {
            if (n == null) continue;
            Cartel(n, indice++);
        }
    }

    // Cada nivel es un cartel de obra: amarillo si está abierto, concreto si no.
    // Se inclinan un poco y alternando el lado, porque una fila perfectamente alineada
    // lee como celdas de una tabla y no como carteles colgados.
    private void Cartel(NivelData nivel, int indice)
    {
        bool abierto = Progreso.EstaDesbloqueado(nivel.numero);
        bool ganado = Progreso.Ganado(nivel.numero);
        int estrellas = Progreso.EstrellasGuardadas(nivel);
        float record = Progreso.MejorTiempo(nivel.numero);

        Color bas = !abierto ? UICartoon.ConcretoClaro
                  : ganado ? UICartoon.VerdeAbierto
                  : UICartoon.AmarilloObra;

        RectTransform cara;
        var btn = UICartoon.Boton(rejilla, "Nivel_" + nivel.numero,
                                  spritePanel, spriteBorde, bas, out cara);
        btn.interactable = abierto;
        var elegido = nivel;
        btn.onClick.AddListener(() => Jugar(elegido));
        btn.transform.localRotation = Quaternion.Euler(0f, 0f, indice % 2 == 0 ? 2f : -2f);

        // Sobre amarillo el número va en marrón; sobre verde o concreto, en crema.
        Color tinta = abierto && !ganado ? UICartoon.MarronBorde : UICartoon.CremaCartel;

        var numero = UICartoon.Texto(cara, "Numero", abierto ? nivel.numero.ToString() : "",
                                     92f, tinta, fuente, true, materialContorno);
        var rtNum = (RectTransform)numero.transform;
        rtNum.anchorMin = new Vector2(0f, 0.42f);
        rtNum.anchorMax = new Vector2(1f, 1.00f);
        rtNum.offsetMin = Vector2.zero; rtNum.offsetMax = Vector2.zero;

        if (!abierto)
        {
            // Candado grande y centrado: de un vistazo se tiene que ver que no se puede
            var cand = UICartoon.Rect("Candado", cara);
            cand.anchorMin = new Vector2(0.5f, 0.5f);
            cand.anchorMax = new Vector2(0.5f, 0.5f);
            cand.sizeDelta = new Vector2(110f, 110f);
            var ci = cand.gameObject.AddComponent<Image>();
            ci.sprite = spriteCandado;
            ci.color = UICartoon.ConcretoOscuro;
            ci.raycastTarget = false;
            return;
        }

        PintarEstrellas(cara, estrellas);

        var pie = UICartoon.Texto(cara, "Pie",
            record > 0f ? record.ToString("0.0") + " s" : "sin récord",
            30f, tinta, fuente);
        var rtPie = (RectTransform)pie.transform;
        rtPie.anchorMin = new Vector2(0f, 0.07f);
        rtPie.anchorMax = new Vector2(1f, 0.23f);
        rtPie.offsetMin = Vector2.zero; rtPie.offsetMax = Vector2.zero;
    }

    // Tres estrellas siempre: se ve lo conseguido y lo que falta. Son sprites y no
    // texto porque la fuente del juego no tiene los glifos ★ y ☆ y salían como cajas
    // vacías: un detalle que solo aparece mirando la pantalla, no compilando.
    private void PintarEstrellas(Transform cara, int conseguidas)
    {
        const float tam = 46f, hueco = 6f;
        for (int i = 0; i < 3; i++)
        {
            var rt = UICartoon.Rect("Estrella" + i, cara);
            rt.anchorMin = new Vector2(0.5f, 0.21f);
            rt.anchorMax = new Vector2(0.5f, 0.21f);
            rt.sizeDelta = new Vector2(tam, tam);
            rt.anchoredPosition = new Vector2((i - 1) * (tam + hueco), tam * 0.5f);
            var img = rt.gameObject.AddComponent<Image>();
            bool llena = i < conseguidas;
            img.sprite = llena ? spriteEstrella : spriteEstrellaHueca;
            img.color = llena ? UICartoon.CremaCartel : UICartoon.MarronBorde;
            img.raycastTarget = false;
        }
    }

    // La primera vez que se juega el nivel 1, antes va la intro: es lo que explica por
    // qué el dino corre. Se ve aquí, con el menú en pausa, y al acabar arranca el nivel.
    private void Jugar(NivelData nivel)
    {
        if (nivel.numero == 1 && intro != null && !Progreso.IntroVista)
        {
            intro.Reproducir(() => Arrancar(nivel));
            return;
        }
        Arrancar(nivel);
    }

    private void Arrancar(NivelData nivel)
    {
        NivelElegido.Elegir(nivel);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Lo llama el GameManager desde el botón "Niveles" del final de partida
    public static void VolverAlMenu()
    {
        NivelElegido.Olvidar();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
