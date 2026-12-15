using UnityEngine;

// Dibuja al dino. Va en el hijo "Vista" del jugador y resuelve tres cosas:
//  1. Elige el sprite segun el estado en vez de deformar uno solo.
//  2. Escala SIEMPRE uniforme: el dibujo nunca se estira ni se aplasta.
//  3. Lo ancla por los pies al fondo del collider, no por el centro.
//
// La altura del dibujo sigue a la del collider, asi que al agacharse el sprite
// baja de tamaño solo lo que baja la caja, y el ancho sale de la proporcion del
// propio dibujo. Eso hace que el dino se vea mas ancho que su hitbox, que es lo
// normal en un runner: perdona roces en vez de castigarlos.
[RequireComponent(typeof(SpriteRenderer))]
public class DinoSprite : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Collider2D cuerpo;

    [Header("Sprites por estado")]
    [SerializeField] private Sprite[] correr;
    [SerializeField] private Sprite salto;
    [SerializeField] private Sprite agachado;
    [Tooltip("Cuadros de correr agachado. Si hay, se animan como la carrera; si no, se usa " +
             "'agachado' fijo con un trote hecho en código para que no parezca que patina.")]
    [SerializeField] private Sprite[] agachadoCorrer;
    [SerializeField] private Sprite muerte;
    [SerializeField] private Sprite quieto;

    [SerializeField] private float cuadrosPorSegundo = 12f;

    // Todo lo de aquí abajo es SOLO dibujo: la caja de choque no se entera. Estirar,
    // aplastar e inclinar el sprite hace que el salto se lea como salto, sin tocar
    // nada de lo que el validador de tramos ya dio por bueno.
    [Header("Animación (solo dibujo, la colisión no cambia)")]
    [Tooltip("A esta velocidad del mundo la carrera va a 'cuadrosPorSegundo'. Más rápido, " +
             "las patas van más rápido: con cadencia fija parecía que patinaba.")]
    [SerializeField] private float velocidadReferencia = 8f;
    [SerializeField] private float estirarAlSaltar = 0.16f;
    [SerializeField] private float aplastarAlCaer = 0.22f;
    [SerializeField] private float aplastarAlAgachar = 0.12f;
    [SerializeField] private float duracionRebote = 0.18f;
    [SerializeField] private float inclinacionMaxima = 9f;
    [Tooltip("El motor de física deja una holgura entre la caja del dino y el suelo " +
             "(contact offset). Medido: 0.015 u = 1.6 px. Se baja el dibujo eso para que " +
             "los pies toquen la línea del suelo.")]
    [SerializeField] private float holguraSuelo = 0.015f;

    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private float reloj;

    // Deformación de un golpe (despegue, aterrizaje, agacharse) que se apaga sola
    private Vector2 golpe;
    private float golpeDesde = -1f;
    private bool enAire, estabaAgachado;
    private float aireDesde;
    private float inclinacion;

    // Escala UNICA del personaje, la misma en todos los estados. Antes se calculaba
    // por estado contra la altura del collider, y como al agacharse la caja mide la
    // mitad, el dino encogia en vez de agacharse. El dibujo de agachado ya viene
    // mas bajo de por si: no hay que encogerlo encima.
    private float escala = -1f;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (player != null) rb = player.GetComponent<Rigidbody2D>();
    }

    // Altura del pixel visible más bajo respecto al pivote, en unidades del sprite. Sale
    // de la malla ajustada (Tight) del sprite, que ya recorta lo transparente; se calcula
    // una vez por sprite.
    private readonly System.Collections.Generic.Dictionary<Sprite, float> pies =
        new System.Collections.Generic.Dictionary<Sprite, float>();

    private float Pies(Sprite s)
    {
        if (pies.TryGetValue(s, out float y)) return y;
        y = float.MaxValue;
        foreach (var v in s.vertices) if (v.y < y) y = v.y;
        if (y == float.MaxValue) y = s.bounds.min.y;
        pies[s] = y;
        return y;
    }

    // x e y: cuánto se ensancha / alarga (negativo = encoge). Se apaga en duracionRebote.
    private void Golpe(float x, float y)
    {
        golpe = new Vector2(x, y);
        golpeDesde = Time.time;
    }

    // Detecta despegues, aterrizajes y agachadas, y devuelve la deformación de ahora
    private Vector2 Deformacion()
    {
        if (!player.IsAlive()) return Vector2.one;

        bool suelo = player.OnGround();
        float vy = rb != null ? rb.linearVelocity.y : 0f;

        // El contacto con el suelo parpadea a ratos (lo mueve el GroundScroller): sin
        // pedir velocidad de subida y un mínimo en el aire, el dino rebotaba solo.
        if (!enAire && !suelo && vy > 2f) { enAire = true; aireDesde = Time.time; Golpe(-estirarAlSaltar, estirarAlSaltar); }
        else if (!enAire && !suelo && vy < -2f) { enAire = true; aireDesde = Time.time; }
        else if (enAire && suelo && Time.time - aireDesde > 0.08f) { enAire = false; Golpe(aplastarAlCaer, -aplastarAlCaer); }

        bool agachado = player.IsCrouching();
        if (agachado && !estabaAgachado) Golpe(aplastarAlAgachar, -aplastarAlAgachar);
        estabaAgachado = agachado;

        if (golpeDesde < 0f) return Vector2.one;
        float p = Mathf.Clamp01((Time.time - golpeDesde) / Mathf.Max(0.01f, duracionRebote));
        float k = (1f - p) * (1f - p);   // fuerte al principio, se apaga suave
        return new Vector2(1f + golpe.x * k, 1f + golpe.y * k);
    }

    // Morro arriba al subir, abajo al caer. En el suelo, recto.
    private float Inclinacion()
    {
        float objetivo = 0f;
        if (player.IsAlive() && enAire && rb != null)
            objetivo = Mathf.Clamp(rb.linearVelocity.y * 1.1f, -inclinacionMaxima, inclinacionMaxima);
        inclinacion = Mathf.Lerp(inclinacion, objetivo, 1f - Mathf.Exp(-14f * Time.deltaTime));
        return inclinacion;
    }

    // LateUpdate: despues de que el jugador ya movio y escalo su transform
    void LateUpdate()
    {
        if (player == null || cuerpo == null) return;

        var s = Elegir();
        if (s == null) return;
        sr.sprite = s;

        float nh = s.rect.height / s.pixelsPerUnit;
        if (nh <= 0f) return;

        // La escala se fija UNA vez, de pie: el sprite de correr debe medir lo que
        // mide la caja estando de pie. A partir de ahi todos los estados usan la misma.
        if (escala < 0f)
        {
            var refSp = (correr != null && correr.Length > 0 && correr[0] != null) ? correr[0] : s;
            float refH = refSp.rect.height / refSp.pixelsPerUnit;
            escala = cuerpo.bounds.size.y / refH;
        }

        var d = Deformacion() * Trote();

        // Dividir por la escala del padre cancela el aplastamiento del agachado
        var padre = transform.parent != null ? transform.parent.lossyScale : Vector3.one;
        transform.localScale = new Vector3(
            escala * d.x / Mathf.Max(0.0001f, padre.x),
            escala * d.y / Mathf.Max(0.0001f, padre.y), 1f);

        // Apoyado en los PIES DIBUJADOS, no en el borde del recuadro: los cuadros de carrera
        // traen 14-16 filas transparentes bajo los pies y el dino flotaba ~2 px. Con la
        // altura YA deformada, para que al aplastarse no se despeguen los pies del suelo.
        transform.position = new Vector3(
            cuerpo.bounds.center.x,
            cuerpo.bounds.min.y - holguraSuelo - Pies(s) * escala * d.y,
            transform.position.z);
        transform.localRotation = Quaternion.Euler(0f, 0f, Inclinacion());
    }

    private Sprite Elegir()
    {
        if (!player.IsAlive() && muerte != null) return muerte;
        // El reloj de cuadros avanza siempre (también agachado): así, al levantarse, la
        // carrera sigue donde iba y el trote agachado lleva el mismo paso
        float ritmo = Mathf.Clamp(ObstacleSpawner.Speed / Mathf.Max(0.1f, velocidadReferencia), 0.6f, 1.8f);
        reloj += Time.deltaTime * cuadrosPorSegundo * ritmo;

        if (player.IsCrouching())
        {
            if (agachadoCorrer != null && agachadoCorrer.Length > 0)
                return agachadoCorrer[Ciclo(agachadoCorrer.Length)];
            if (agachado != null) return agachado;
        }
        if (!player.OnGround() && salto != null) return salto;

        if (correr != null && correr.Length > 0) return correr[Ciclo(correr.Length)];
        return quieto;
    }

    private int Ciclo(int n) => ((int)reloj % n + n) % n;

    // Trote del agachado fijo: sin cuadros propios, los pies no se mueven y parecía que
    // patinaba. Un rebote corto al paso de la carrera (dos por ciclo, como dos pisadas)
    // da sensación de ir corriendo. Se apaga solo si hay cuadros de verdad.
    private Vector2 Trote()
    {
        if (!player.IsAlive() || !player.IsCrouching() || !player.OnGround()) return Vector2.one;
        if (agachadoCorrer != null && agachadoCorrer.Length > 0) return Vector2.one;
        int n = (correr != null && correr.Length > 0) ? correr.Length : 6;
        float fase = reloj / n * 2f * Mathf.PI * 2f;   // dos pisadas por ciclo de carrera
        float s = Mathf.Abs(Mathf.Sin(fase * 0.5f));
        return new Vector2(1f + 0.035f * (1f - s), 1f - 0.05f * (1f - s));
    }
}
