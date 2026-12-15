using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Tutorial del nivel 1. En el móvil no había ninguna pista de que tocar = saltar y
// deslizar hacia abajo = agacharse (en el PC se intuye por las teclas).
//
// Fuerza los primeros tramos (dos bloques, luego un triplay) y, justo antes de cada uno
// de los dos primeros obstáculos, CONGELA el juego con el cartel de qué hacer. Solo sigue
// cuando el jugador hace lo correcto: así lo aprende haciéndolo, no leyendo.
// Sale hasta que se completa una vez (Progreso.TutorialVisto).
public class Tutorial : MonoBehaviour
{
    [SerializeField] private ObstacleSpawner spawner;
    [SerializeField] private PlayerController jugador;
    [SerializeField] private PatronData tramoSalto;     // dos bloques
    [SerializeField] private PatronData tramoAgachar;   // triplay solo
    [SerializeField] private TMP_FontAsset fuente;
    [SerializeField] private Material materialContorno;
    [SerializeField] private Sprite spritePanel;
    [SerializeField] private Sprite spriteBorde;
    [Tooltip("El dino agarrándose la panza y señalando a la derecha: va junto al cartel y " +
             "señala hacia donde llega el obstáculo.")]
    [SerializeField] private Sprite spriteGuia;
    [Tooltip("Segundos antes de llegar al obstáculo en que se congela. Con salto de 0.75 s " +
             "en el aire, a esta distancia el salto lo pasa de sobra.")]
    [SerializeField] private float antelacionSalto = 0.32f;
    [SerializeField] private float antelacionAgachar = 0.30f;

    // La pausa lo mira al acabar su cuenta atrás: no debe descongelar un paso del tutorial
    public static bool Congelado { get; private set; }

    enum Paso { Salto, Agachar, Fin }
    private Paso paso;
    private Rigidbody2D rb;
    private Transform contenedor;
    private RectTransform cartel, gesto, circulo, flecha, guia;
    private TextMeshProUGUI texto;

    void Awake() => Congelado = false;

    void Start()
    {
        var n = NivelElegido.Actual;
        bool toca = n != null && n.numero == 1 && !n.infinito && !Progreso.TutorialVisto
                    && spawner != null && jugador != null;
        if (!toca) { enabled = false; return; }

        rb = jugador.GetComponent<Rigidbody2D>();
        contenedor = GameObject.Find("ObstaclesContainer")?.transform;
        spawner.Forzar(tramoSalto, tramoAgachar);
        Construir();
        paso = Paso.Salto;
    }

    void Update()
    {
        if (paso == Paso.Fin || !jugador.IsAlive()) return;

        if (!Congelado)
        {
            string buscado = paso == Paso.Salto ? "Bloque" : "Triplay";
            float t = SegundosHasta(buscado);
            if (t < (paso == Paso.Salto ? antelacionSalto : antelacionAgachar)) Congelar();
            return;
        }

        Animar();
        // Con el juego congelado el jugador sigue leyendo toques (Update corre con tiempo
        // 0): se mira si hizo lo que tocaba.
        if (paso == Paso.Salto && rb.linearVelocity.y > 1f) Seguir(Paso.Agachar);
        else if (paso == Paso.Agachar)
        {
            if (jugador.IsCrouching()) Seguir(Paso.Fin);
            // Saltar aquí lo estrellaría contra el triplay: se anula y se sigue esperando
            else if (rb.linearVelocity.y > 1f) rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        }
    }

    // Tiempo hasta que el borde izquierdo del obstáculo más cercano de ese tipo toque al dino
    private float SegundosHasta(string nombre)
    {
        if (contenedor == null) return float.MaxValue;
        var cj = jugador.GetComponent<Collider2D>();
        float mejor = float.MaxValue;
        foreach (Transform o in contenedor)
        {
            if (!o.name.StartsWith(nombre)) continue;
            foreach (var c in o.GetComponentsInChildren<Collider2D>())
            {
                if (!c.CompareTag("Obstacle")) continue;
                float d = c.bounds.min.x - cj.bounds.max.x;
                if (d >= 0f && d < mejor) mejor = d;
            }
        }
        return mejor == float.MaxValue ? float.MaxValue : mejor / Mathf.Max(0.1f, ObstacleSpawner.Speed);
    }

    private void Congelar()
    {
        Congelado = true;
        Time.timeScale = 0f;
        bool movil = Application.isMobilePlatform;
        texto.text = paso == Paso.Salto
            ? (movil ? "¡TOCA LA PANTALLA\nPARA SALTAR!" : "¡TOCA LA PANTALLA O\nPULSA ESPACIO PARA SALTAR!")
            : (movil ? "¡DESLIZA HACIA ABAJO PARA AGACHARTE!\n<size=70%>Sin soltar el dedo, sigues abajo</size>"
                     : "¡DESLIZA HACIA ABAJO O PULSA FLECHA ABAJO!\n<size=70%>Mientras no sueltes, sigues agachado</size>");
        circulo.gameObject.SetActive(paso == Paso.Salto);
        flecha.gameObject.SetActive(paso == Paso.Agachar);
        cartel.gameObject.SetActive(true);
        gesto.gameObject.SetActive(true);
    }

    private void Seguir(Paso siguiente)
    {
        cartel.gameObject.SetActive(false);
        gesto.gameObject.SetActive(false);
        Congelado = false;
        Time.timeScale = 1f;
        paso = siguiente;
        if (paso == Paso.Fin) StartCoroutine(Despedida());
    }

    // Lo último que hay que saber: la barra. Se da por visto al llegar aquí.
    private IEnumerator Despedida()
    {
        Progreso.TutorialVisto = true;
        yield return new WaitForSeconds(1.2f);   // que pase el triplay antes de hablar
        texto.text = "¡ASÍ SE HACE!\nLlega al baño antes de que se vacíe la barra";
        cartel.gameObject.SetActive(true);
        yield return new WaitForSeconds(3.5f);
        cartel.gameObject.SetActive(false);
    }

    // Círculo que late (tocar) o flecha que baja (deslizar), con tiempo no escalado
    private void Animar()
    {
        float t = Time.unscaledTime;
        // el guía se balancea de impaciencia
        if (guia != null) guia.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 7f) * 3f);
        if (circulo.gameObject.activeSelf)
        {
            float p = (t * 1.6f) % 1f;
            circulo.localScale = Vector3.one * Mathf.Lerp(0.6f, 1.25f, p);
            foreach (var g in circulo.GetComponentsInChildren<Graphic>())
            { var c = g.color; c.a = 1f - p * 0.8f; g.color = c; }
        }
        if (flecha.gameObject.activeSelf)
        {
            float p = (t * 1.3f) % 1f;
            flecha.anchoredPosition = new Vector2(0f, Mathf.Lerp(90f, -90f, p));
            foreach (var g in flecha.GetComponentsInChildren<Graphic>())
            { var c = g.color; c.a = p < 0.8f ? 1f : (1f - p) * 5f; g.color = c; }
        }
    }

    private void Construir()
    {
        var raiz = (RectTransform)transform;
        UICartoon.Estirar(raiz);

        UICartoon.Cartel(raiz, "Cartel", spritePanel, spriteBorde, UICartoon.CremaCartel, out cartel);
        cartel.anchorMin = new Vector2(0.24f, 0.70f);
        cartel.anchorMax = new Vector2(0.76f, 0.86f);
        cartel.offsetMin = cartel.offsetMax = Vector2.zero;
        foreach (var g in cartel.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
        texto = UICartoon.Texto(cartel, "Texto", "", 56f, UICartoon.MarronBorde, fuente);
        UICartoon.Estirar((RectTransform)texto.transform, 16f);
        texto.enableAutoSizing = true; texto.fontSizeMin = 28f; texto.fontSizeMax = 56f;

        // El dino guía, asomando por la izquierda del cartel y señalando hacia la derecha
        // (de donde vienen los obstáculos). Es hijo del cartel: sale y se va con él.
        if (spriteGuia != null)
        {
            guia = UICartoon.Rect("Guia", cartel);
            // más abajo que el cartel: arriba a la izquierda está el texto "Baño: N m"
            guia.anchorMin = new Vector2(-0.30f, -1.15f);
            guia.anchorMax = new Vector2(0.02f, 0.65f);
            guia.offsetMin = guia.offsetMax = Vector2.zero;
            var gi = guia.gameObject.AddComponent<Image>();
            gi.sprite = spriteGuia; gi.preserveAspect = true; gi.raycastTarget = false;
        }
        cartel.gameObject.SetActive(false);

        // Zona del gesto, en el centro de la pantalla
        gesto = UICartoon.Rect("Gesto", raiz);
        gesto.anchorMin = gesto.anchorMax = new Vector2(0.62f, 0.42f);
        gesto.sizeDelta = new Vector2(260f, 260f);

        circulo = UICartoon.Rect("Circulo", gesto);
        circulo.sizeDelta = new Vector2(200f, 200f);
        var aro = circulo.gameObject.AddComponent<Image>();
        aro.sprite = spriteBorde; aro.type = Image.Type.Sliced; aro.pixelsPerUnitMultiplier = 0.35f;
        aro.color = UICartoon.AmarilloObra; aro.raycastTarget = false;
        var punto = UICartoon.Rect("Punto", circulo);
        punto.sizeDelta = new Vector2(70f, 70f);
        var pi = punto.gameObject.AddComponent<Image>();
        pi.sprite = spritePanel; pi.type = Image.Type.Sliced; pi.pixelsPerUnitMultiplier = 0.6f;
        pi.color = UICartoon.AmarilloObra; pi.raycastTarget = false;

        // Flecha hacia abajo: un palo y dos barras en V
        flecha = UICartoon.Rect("Flecha", gesto);
        flecha.sizeDelta = new Vector2(120f, 160f);
        Barra(flecha, new Vector2(0f, 20f), new Vector2(26f, 130f), 0f);
        Barra(flecha, new Vector2(-24f, -36f), new Vector2(26f, 80f), 45f);
        Barra(flecha, new Vector2(24f, -36f), new Vector2(26f, 80f), -45f);

        gesto.gameObject.SetActive(false);
    }

    private void Barra(RectTransform padre, Vector2 pos, Vector2 tam, float giro)
    {
        var b = UICartoon.Rect("Barra", padre);
        b.anchoredPosition = pos; b.sizeDelta = tam;
        b.localRotation = Quaternion.Euler(0f, 0f, giro);
        var img = b.gameObject.AddComponent<Image>();
        img.color = UICartoon.AmarilloObra; img.raycastTarget = false;
        var o = b.gameObject.AddComponent<Outline>();
        o.effectColor = UICartoon.MarronBorde; o.effectDistance = new Vector2(4f, -4f);
    }
}
