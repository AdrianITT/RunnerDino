using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Pantalla de opciones del menú: volumen de música y de efectos, y borrar el progreso.
// Se arma en código con UICartoon, como la intro y la rejilla de niveles.
public class Opciones : MonoBehaviour
{
    [SerializeField] private TMP_FontAsset fuente;
    [SerializeField] private Material materialContorno;
    [SerializeField] private Sprite spritePanel;
    [SerializeField] private Sprite spriteBorde;

    const float SegundosConfirmar = 3f;

    private RectTransform pantalla;
    private TextMeshProUGUI textoBorrar;
    private float confirmarHasta = -1f;
    private float ultimoPitido;

    public void Abrir()
    {
        if (pantalla == null) Construir();
        transform.SetAsLastSibling();
        confirmarHasta = -1f;
        textoBorrar.text = "BORRAR PROGRESO";
        pantalla.gameObject.SetActive(true);
    }

    private void Cerrar()
    {
        Sonido.Guardar();
        pantalla.gameObject.SetActive(false);
    }

    // Dos toques: borrar 15 niveles de récords por un toque perdido sería imperdonable
    private void Borrar()
    {
        if (Time.unscaledTime > confirmarHasta)
        {
            confirmarHasta = Time.unscaledTime + SegundosConfirmar;
            textoBorrar.text = "¿SEGURO? TOCA OTRA VEZ";
            return;
        }
        Progreso.Borrar();
        Sonido.Guardar();
        SelectorNiveles.VolverAlMenu();   // recarga: rejilla, récords e intro desde cero
    }

    void Update()
    {
        if (textoBorrar != null && confirmarHasta > 0f && Time.unscaledTime > confirmarHasta)
        {
            confirmarHasta = -1f;
            textoBorrar.text = "BORRAR PROGRESO";
        }
    }

    private void Construir()
    {
        var raiz = (RectTransform)transform;
        UICartoon.Estirar(raiz);

        pantalla = UICartoon.Rect("Pantalla", raiz);
        UICartoon.Estirar(pantalla);
        var velo = pantalla.gameObject.AddComponent<Image>();
        var c = UICartoon.MarronBorde; c.a = 0.75f;
        velo.color = c;   // tapa y bloquea el menú de detrás

        UICartoon.Cartel(pantalla, "Cartel", spritePanel, spriteBorde, UICartoon.CremaCartel, out var cartel);
        cartel.anchorMin = new Vector2(0.3f, 0.14f);
        cartel.anchorMax = new Vector2(0.7f, 0.86f);
        cartel.offsetMin = Vector2.zero; cartel.offsetMax = Vector2.zero;

        var titulo = UICartoon.Texto(cartel, "Titulo", "OPCIONES", 72f, UICartoon.AmarilloObra, fuente, true, materialContorno);
        Zona((RectTransform)titulo.transform, 0.80f, 0.96f);

        Fila(cartel, "Música", 0.62f, Sonido.VolumenMusica, v => Sonido.VolumenMusica = v, false);
        Fila(cartel, "Efectos", 0.45f, Sonido.VolumenEfectos, v => Sonido.VolumenEfectos = v, true);

        var borrar = UICartoon.Boton(cartel, "Borrar", spritePanel, spriteBorde, UICartoon.RojoAlerta, out var caraB);
        Zona((RectTransform)borrar.transform, 0.22f, 0.34f, 0.12f, 0.88f);
        textoBorrar = UICartoon.Texto(caraB, "Texto", "BORRAR PROGRESO", 38f, UICartoon.CremaCartel, fuente, true, materialContorno);
        textoBorrar.enableAutoSizing = true; textoBorrar.fontSizeMin = 24f; textoBorrar.fontSizeMax = 38f;
        UICartoon.Estirar((RectTransform)textoBorrar.transform, 14f);
        borrar.onClick.AddListener(Borrar);

        var listo = UICartoon.Boton(cartel, "Listo", spritePanel, spriteBorde, UICartoon.VerdeAbierto, out var caraL);
        Zona((RectTransform)listo.transform, 0.05f, 0.17f, 0.28f, 0.72f);
        UICartoon.Texto(caraL, "Texto", "LISTO", 44f, UICartoon.CremaCartel, fuente, true, materialContorno);
        listo.onClick.AddListener(Cerrar);

        pantalla.gameObject.SetActive(false);
    }

    // Etiqueta a la izquierda y barra de volumen a la derecha
    private void Fila(RectTransform padre, string nombre, float y, float valor,
                      System.Action<float> alCambiar, bool pitarAlMover)
    {
        var etiqueta = UICartoon.Texto(padre, nombre, nombre, 46f, UICartoon.MarronBorde, fuente);
        etiqueta.alignment = TextAlignmentOptions.Left;
        Zona((RectTransform)etiqueta.transform, y, y + 0.1f, 0.08f, 0.40f);

        var rt = UICartoon.Rect("Barra" + nombre, padre);
        Zona(rt, y + 0.02f, y + 0.08f, 0.42f, 0.92f);
        var slider = rt.gameObject.AddComponent<Slider>();

        var fondo = UICartoon.Capa(rt, "Fondo", spritePanel, UICartoon.ConcretoOscuro);
        fondo.pixelsPerUnitMultiplier = 4f;   // el borde de 44 px es para carteles, no para una barra fina

        var area = UICartoon.Rect("Relleno", rt);
        UICartoon.Estirar(area, 6f);
        var relleno = UICartoon.Capa(area, "Fill", spritePanel, UICartoon.AmarilloObra);
        relleno.pixelsPerUnitMultiplier = 4f;

        // Recorrido del asa metido medio asa por cada lado: si no, al 100 % sobresale
        var zonaAsa = UICartoon.Rect("ZonaAsa", rt);
        UICartoon.Estirar(zonaAsa);
        zonaAsa.offsetMin = new Vector2(28f, 0f);
        zonaAsa.offsetMax = new Vector2(-28f, 0f);
        var asa = UICartoon.Rect("Asa", zonaAsa);
        asa.sizeDelta = new Vector2(56f, 0f);
        var asaImg = asa.gameObject.AddComponent<Image>();
        asaImg.sprite = spritePanel; asaImg.type = Image.Type.Sliced; asaImg.pixelsPerUnitMultiplier = 3f;
        asaImg.color = UICartoon.NaranjaObra;
        var asaBorde = UICartoon.Capa(asa, "Contorno", spriteBorde, UICartoon.MarronBorde);
        asaBorde.pixelsPerUnitMultiplier = 3f;
        asaBorde.raycastTarget = false;
        asa.anchorMin = new Vector2(0f, -0.35f); asa.anchorMax = new Vector2(0f, 1.35f);

        slider.fillRect = (RectTransform)relleno.transform;
        slider.handleRect = asa;
        slider.targetGraphic = asaImg;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f; slider.maxValue = 1f;
        slider.value = valor;
        slider.onValueChanged.AddListener(v =>
        {
            alCambiar(v);
            // Para los efectos, oír el volumen nuevo al moverlo (sin ametrallar)
            if (pitarAlMover && Time.unscaledTime - ultimoPitido > 0.15f)
            {
                ultimoPitido = Time.unscaledTime;
                Sonido.Tocar(Sonido.Efecto.Boton);
            }
        });
    }

    private static void Zona(RectTransform rt, float yMin, float yMax, float xMin = 0f, float xMax = 1f)
    {
        rt.anchorMin = new Vector2(xMin, yMin);
        rt.anchorMax = new Vector2(xMax, yMax);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
