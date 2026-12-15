using System.Collections;
using UnityEngine;

// El "dónde" de cada nivel: suelo, fondo y altura (niveles de andamios 6-10), y la
// escena corta de la grúa que sube al dino a mitad del nivel 9.
//
// Lo lee todo de NivelData. Un nivel sin datos de escenario se queda con la obra de
// siempre, así que los niveles 1-5, 11-15 e infinito no notan nada.
//
// El escenario se aplica en Awake, ANTES del Start de Parallax: Parallax crea sus copias
// en Start clonando la pieza original, y así las copias nacen ya con el cambio.
public class Escenario : MonoBehaviour
{
    [SerializeField] private ObstacleSpawner spawner;
    [SerializeField] private SpriteRenderer piso;       // Ground/Vista
    [SerializeField] private Parallax fondo;            // FondoCiudad
    [SerializeField] private Rigidbody2D jugador;
    [SerializeField] private Transform contenedor;      // ObstaclesContainer
    [SerializeField] private SpriteRenderer vistaJugador; // Player/Vista: se esconde mientras cuelga

    [Header("Grúa")]
    [SerializeField] private Sprite spriteGancho;       // pivote en el fondo del gancho
    [SerializeField] private Sprite spriteColgado;      // pivote donde el gancho agarra el chaleco
    [SerializeField] private Color colorCable = new Color(0.37f, 0.31f, 0.24f);
    [Tooltip("Metros antes de la grúa en que deja de salir nada, para que la pantalla se vacíe.")]
    [SerializeField] private float metrosDeAviso = 30f;
    [SerializeField] private float bajaGancho = 0.8f;
    [SerializeField] private float subeConDino = 1.1f;
    [SerializeField] private float bajaConDino = 1.0f;

    public static bool GruaActiva { get; private set; }

    private NivelData nivel;
    private float fondoY0;          // altura original del fondo
    private Vector3 jugadorSuelo;   // donde corre el dino
    private bool gruaHecha;
    private Sprite blanco;

    void Awake()
    {
        GruaActiva = false;   // static: sobrevive a la recarga de escena
        nivel = NivelElegido.Actual != null ? NivelElegido.Actual : (spawner != null ? spawner.Nivel : null);
        if (fondo != null) fondoY0 = fondo.transform.position.y;
        if (jugador != null) jugadorSuelo = jugador.transform.position;
        if (nivel == null) return;

        if (piso != null)
        {
            PonerPiso(nivel.piso, nivel.tintePiso);
        }
        if (fondo != null)
        {
            var sr = fondo.GetComponent<SpriteRenderer>();
            if (nivel.fondo != null) sr.sprite = nivel.fondo;
            sr.color = nivel.tinteFondo;
            if (nivel.escalaFondo > 0f) fondo.transform.localScale *= nivel.escalaFondo;
            var p = fondo.transform.position;
            fondo.transform.position = new Vector3(p.x, fondoY0 + nivel.alturaFondo, p.z);
        }
        if (nivel.cielo.a > 0f && Camera.main != null) Camera.main.backgroundColor = nivel.cielo;
    }

    // Un suelo nuevo es UN tramo (entre dos postes) puesto en fila, como hijos del piso
    // de obra (que se esconde). Se alinea con el borde de arriba del piso de obra, que es
    // donde está el collider: los obstáculos y el dino no notan el cambio. Su ancho está
    // calculado para que 4 tramos midan lo que GroundScroller adelanta de golpe (4.966),
    // y así el salto del scroll no se ve.
    // (El modo Tiled del SpriteRenderer no sirvió: con la escala no uniforme del padre
    // dibujaba un solo tramo aunque `size` dijera 20 de ancho.)
    private Transform tramos;
    private Sprite pisoPuesto;
    private void PonerPiso(Sprite s, Color tinte)
    {
        if (s == null) { piso.color = tinte; return; }
        if (s != pisoPuesto)
        {
            pisoPuesto = s;
            if (tramos != null) Destroy(tramos.gameObject);
            tramos = new GameObject("Tramos").transform;
            tramos.SetParent(piso.transform, false);
            var b = piso.sprite.bounds;          // el piso de obra, en su espacio local
            float w = s.bounds.size.x;
            float y = b.max.y - s.bounds.max.y;  // bordes de arriba a la misma altura
            int n = Mathf.CeilToInt(b.size.x / w) + 1;
            for (int i = 0; i < n; i++)
            {
                var sr = new GameObject("Tramo").AddComponent<SpriteRenderer>();
                sr.transform.SetParent(tramos, false);
                sr.transform.localPosition = new Vector3(b.min.x + w * i - s.bounds.min.x, y, 0f);
                sr.sprite = s;
                sr.sortingLayerID = piso.sortingLayerID;
                sr.sortingOrder = piso.sortingOrder;
            }
            piso.enabled = false;
        }
        foreach (Transform t in tramos) t.GetComponent<SpriteRenderer>().color = tinte;
    }

    void Update()
    {
        if (gruaHecha || nivel == null || nivel.metroGrua <= 0f || spawner == null) return;

        // Antes de la grúa deja de salir nada; al llegar, espera a que no quede nada
        // por delante del dino (engancharlo con un obstáculo encima sería injusto)
        if (spawner.Recorrido >= nivel.metroGrua - metrosDeAviso) spawner.PausarSpawn = true;
        if (spawner.Recorrido >= nivel.metroGrua && PantallaLimpia())
        {
            gruaHecha = true;
            StartCoroutine(Grua());
        }
    }

    private bool PantallaLimpia()
    {
        if (contenedor == null) return true;
        float x = jugadorSuelo.x - 1.5f;
        foreach (Transform t in contenedor)
            if (t.position.x > x) return false;
        return true;
    }

    // ------------------------------------------------------------------ escena

    private IEnumerator Grua()
    {
        GruaActiva = true;
        ObstacleSpawner.Detenido = true;
        float multAguante = Aguante.Multiplicador;
        Aguante.Multiplicador = 0f;   // colgado de la grúa no se gastan las ganas

        var cam = Camera.main;
        float arriba = cam.transform.position.y + cam.orthographicSize;
        var colJugador = jugador.GetComponent<Collider2D>();
        float pies = colJugador != null ? colJugador.bounds.min.y : jugadorSuelo.y - 0.5f;
        float mitadDino = colJugador != null ? colJugador.bounds.extents.y : 0.5f;

        // Si estaba saltando, se le baja al suelo primero
        jugador.simulated = false;
        jugador.linearVelocity = Vector2.zero;
        yield return Mover(jugador.transform, jugador.transform.position, jugadorSuelo, 0.15f);
        pies = jugadorSuelo.y - mitadDino;

        // Dónde agarra el gancho: el pivote del dibujo colgado es el punto del chaleco
        // por donde lo coge. Se coloca para que, colgado, los pies queden en el suelo y
        // el cuerpo encima del dino de verdad: el cambio de dibujo casi no se nota.
        float bajoPivote = spriteColgado != null ? -spriteColgado.bounds.min.y : mitadDino;
        float centroX = spriteColgado != null ? spriteColgado.bounds.center.x : 0f;
        var agarre = new Vector3(jugadorSuelo.x - centroX, pies + bajoPivote, 0f);

        var gancho = CrearGancho();
        float fuera = arriba + 1.5f;

        // 1. baja el gancho
        yield return Mover(gancho, new Vector3(agarre.x, fuera, 0f), agarre, bajaGancho);
        // 2. lo engancha: se cambia el dino normal por el dibujo colgado
        var colgado = Colgar(gancho);
        yield return new WaitForSeconds(0.25f);
        // 3. sube hasta salir de pantalla (el colgado va de hijo del gancho)
        yield return Balanceo(gancho, agarre.y, fuera + 1.3f, agarre.x, subeConDino);
        // 4. fuera de cámara: ya estamos arriba
        CambiarEscenario();
        yield return new WaitForSeconds(0.35f);
        // 5. baja al nuevo suelo y lo suelta
        yield return Balanceo(gancho, fuera + 1.3f, agarre.y, agarre.x, bajaConDino);
        if (colgado != null) Destroy(colgado);
        if (vistaJugador != null) vistaJugador.enabled = true;
        jugador.transform.position = jugadorSuelo;
        jugador.simulated = true;
        jugador.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(0.15f);
        // 6. el gancho se va y se sigue corriendo
        yield return Mover(gancho, gancho.position, new Vector3(agarre.x, fuera, 0f), 0.5f);
        Destroy(gancho.gameObject);

        Aguante.Multiplicador = multAguante;
        ObstacleSpawner.Detenido = false;
        spawner.PausarSpawn = false;
        GruaActiva = false;
    }

    private void CambiarEscenario()
    {
        if (piso != null)
        {
            PonerPiso(nivel.pisoTrasGrua, nivel.tintePisoTrasGrua);
        }
        if (fondo != null) fondo.Cambiar(nivel.fondoTrasGrua, nivel.tinteFondoTrasGrua, fondoY0 + nivel.alturaFondoTrasGrua);
        if (nivel.cieloTrasGrua.a > 0f) Camera.main.backgroundColor = nivel.cieloTrasGrua;
    }

    private static IEnumerator Mover(Transform t, Vector3 desde, Vector3 hasta, float dur)
    {
        for (float s = 0f; s < dur; s += Time.deltaTime)
        {
            t.position = Vector3.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, s / dur));
            yield return null;
        }
        t.position = hasta;
    }

    // Sube o baja con un vaivén leve, para que se lea "colgando" y no "ascensor"
    private static IEnumerator Balanceo(Transform gancho, float yDesde, float yHasta, float x0, float dur)
    {
        for (float s = 0f; s <= dur; s += Time.deltaTime)
        {
            float y = Mathf.Lerp(yDesde, yHasta, Mathf.SmoothStep(0f, 1f, Mathf.Min(1f, s / dur)));
            gancho.position = new Vector3(x0 + Mathf.Sin(s * 9f) * 0.08f, y, 0f);
            gancho.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(s * 9f + 1f) * 4f);
            yield return null;
        }
        gancho.position = new Vector3(x0, yHasta, 0f);
        gancho.localRotation = Quaternion.identity;
    }

    private GameObject Colgar(Transform gancho)
    {
        if (spriteColgado == null) return null;
        if (vistaJugador != null) vistaJugador.enabled = false;
        var go = new GameObject("DinoColgado");
        go.transform.SetParent(gancho, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = spriteColgado;
        sr.sortingOrder = vistaJugador != null ? vistaJugador.sortingOrder : 5;
        return go;
    }

    // Gancho (sprite) + un cable que sube hasta salir de pantalla. El dibujo trae un
    // trozo de cable; el resto es un rectángulo del mismo color.
    private Transform CrearGancho()
    {
        var raiz = new GameObject("Gancho").transform;
        raiz.position = new Vector3(0f, 20f, 0f);
        int orden = (vistaJugador != null ? vistaJugador.sortingOrder : 5) + 1;
        float tope = 0f;
        if (spriteGancho != null)
        {
            var sr = new GameObject("Dibujo").AddComponent<SpriteRenderer>();
            sr.transform.SetParent(raiz, false);
            sr.sprite = spriteGancho;
            sr.sortingOrder = orden;
            tope = spriteGancho.bounds.max.y;
        }
        if (blanco == null)
            blanco = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0f), 4f);
        var cable = new GameObject("Cable").AddComponent<SpriteRenderer>();
        cable.transform.SetParent(raiz, false);
        cable.transform.localPosition = new Vector3(0f, tope - 0.02f, 0f);
        cable.transform.localScale = new Vector3(0.065f, 14f, 1f);   // el sprite blanco mide 1x1
        cable.sprite = blanco;
        cable.color = colorCable;
        cable.sortingOrder = orden;
        return raiz;
    }
}
