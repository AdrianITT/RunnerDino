using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// Pantalla que sale al GANAR un nivel: el remate de la historia (qué salió mal al llegar
// al baño), el resultado de la carrera y adónde ir después.
//
// Sustituye al cartel de victoria en vez de ir detrás de él: dos pantallas seguidas
// serían un toque de más entre nivel y nivel, y en un runner lo que se quiere es volver
// a correr cuanto antes. Perder sigue usando el cartel de final de siempre.
public class PantallaHistoria : MonoBehaviour
{
    [SerializeField] private GameObject raiz;
    [SerializeField] private TextMeshProUGUI titulo;
    [SerializeField] private TextMeshProUGUI texto;
    [SerializeField] private TextMeshProUGUI resultado;
    [SerializeField] private Image imagen;
    [SerializeField] private Sprite imagenPorDefecto;   // mientras falte la ilustración del nivel
    [SerializeField] private Image[] estrellas;
    [SerializeField] private Sprite estrellaLlena;
    [SerializeField] private Sprite estrellaHueca;
    [SerializeField] private Button botonSiguiente;
    [SerializeField] private TextMeshProUGUI textoSiguiente;
    [SerializeField] private Button botonNiveles;
    [SerializeField] private Button botonOtraVez;

    private NivelData siguiente;

    void Awake()
    {
        if (raiz != null) raiz.SetActive(false);
        if (botonSiguiente != null) botonSiguiente.onClick.AddListener(IrSiguiente);
        if (botonNiveles != null) botonNiveles.onClick.AddListener(SelectorNiveles.VolverAlMenu);
        if (botonOtraVez != null) botonOtraVez.onClick.AddListener(OtraVez);
        foreach (var b in new[] { botonSiguiente, botonNiveles, botonOtraVez })
            if (b != null) b.onClick.AddListener(() => Sonido.Tocar(Sonido.Efecto.Boton));
    }

    static readonly string[] NombresLogro = { "LLEGASTE", "RÁPIDO", "AGUANTE" };
    private readonly TextMeshProUGUI[] etiquetas = new TextMeshProUGUI[3];

    // Conseguido en amarillo como su estrella; lo que falta, gris
    private static string Logro(string nombre, bool si) =>
        si ? "<color=#F2B21C>" + nombre + "</color>" : "<color=#8C877E>" + nombre + "</color>";

    // El nombre debajo de cada estrella. Se crea la primera vez, con la fuente y el
    // contorno del texto de resultado para que case con el resto de la pantalla.
    private TextMeshProUGUI Etiqueta(int i)
    {
        if (etiquetas[i] != null) return etiquetas[i];
        var t = UICartoon.Texto(estrellas[i].transform, "Logro", "", 24f, Color.white,
                                resultado.font, true, resultado.fontSharedMaterial);
        var rt = (RectTransform)t.transform;
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.sizeDelta = new Vector2(150f, 32f);
        rt.anchoredPosition = new Vector2(0f, -2f);
        t.textWrappingMode = TextWrappingModes.NoWrap;
        etiquetas[i] = t;
        return t;
    }

    public void Mostrar(NivelData nivel, float tiempo, bool nuevoRecord,
                        bool rapido, bool aguanto)
    {
        if (raiz == null || nivel == null) return;

        titulo.text = "NIVEL " + nivel.numero + " · " + nivel.titulo.ToUpper();
        texto.text = string.IsNullOrEmpty(nivel.historia) ? "Llegaste al baño… por ahora." : nivel.historia;
        resultado.text = tiempo.ToString("0.0") + " s" + (nuevoRecord ? "   ¡NUEVO RÉCORD!" : "");

        // Cada estrella es UN logro con su nombre debajo, y se rellena la del logro
        // conseguido, no "las N primeras": dos estrellas no dicen si faltó correr o
        // faltó aguantar, y sin eso no se sabe qué mejorar
        bool[] logros = { true, rapido, aguanto };
        for (int i = 0; i < estrellas.Length && i < logros.Length; i++)
        {
            estrellas[i].sprite = logros[i] ? estrellaLlena : estrellaHueca;
            estrellas[i].color = logros[i] ? UICartoon.AmarilloObra : UICartoon.CremaCartel;
            Etiqueta(i).text = Logro(NombresLogro[i], logros[i]);
        }

        var sp = nivel.imagenHistoria != null ? nivel.imagenHistoria : imagenPorDefecto;
        imagen.sprite = sp;
        imagen.enabled = sp != null;


        var selector = FindFirstObjectByType<SelectorNiveles>();
        siguiente = selector != null ? selector.Siguiente(nivel) : null;
        // En el último nivel no hay siguiente: el botón lleva al menú y lo dice
        if (textoSiguiente != null) textoSiguiente.text = siguiente != null ? "SIGUIENTE" : "AL MENÚ";

        raiz.SetActive(true);
    }

    private void IrSiguiente()
    {
        if (siguiente == null) { SelectorNiveles.VolverAlMenu(); return; }
        NivelElegido.Elegir(siguiente);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OtraVez()
    {
        // La selección del nivel actual se mantiene: recargar basta
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
