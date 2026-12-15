using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [System.Serializable]
    public class ObstacleType
    {
        public GameObject prefab;
        public float spawnY;          // Suelo: apoyado en el piso. Elevado: altura de la cabeza
        public bool allowGroups = true;
        public float minDistance = 0f;  // No aparece antes de recorrer estos metros
    }

    // Velocidad del mundo: la usan el suelo y los obstáculos. Ya incluye el modificador.
    public static float Speed { get; private set; }

    // Mundo parado (escena de la grúa): velocidad 0, no sube la dificultad, no sale nada
    public static bool Detenido { get; set; }
    // Dejar de soltar tramos sin parar el mundo: la grúa lo usa para que la pantalla se
    // vacíe antes de enganchar al dino
    public bool PausarSpawn { get; set; }

    // Modificador temporal de velocidad (charco de cemento, piso mojado...)
    public static float SpeedFactor { get; private set; } = 1f;
    public static float FactorRemaining { get; private set; }
    public static string FactorLabel { get; private set; }
    public static Color FactorColor { get; private set; }

    public static void ApplySpeedFactor(float factor, float duration, string label, Color color)
    {
        SpeedFactor = factor;
        FactorRemaining = duration;
        FactorLabel = label;
        FactorColor = color;
    }

    [SerializeField] private NivelData nivel;   // El nivel activo. Si falta, se usan los valores de abajo.
    [SerializeField] private PatronData[] patrones;   // Catalogo de tramos diseñados a mano
    // Pausa entre tramo y tramo, en segundos. La pone el nivel: es la palanca de
    // dificultad más fuerte (D5). Nunca por debajo del vuelo del salto (D9).
    [SerializeField] private float respiroMin = 0.85f;
    [SerializeField] private float respiroMax = 1.6f;
    [Tooltip("Con la barra de aguante por debajo de esta fracción, el siguiente tramo se elige " +
             "entre los que traen un Pepto (si hay alguno disponible). 0 = sin rescate.")]
    [SerializeField, Range(0f, 1f)] private float umbralRescate = 0.35f;
    [SerializeField] private ObstacleType[] obstacleTypes;
    [SerializeField] private Transform container;
    [SerializeField] private float spawnPositionX = 10f;

    // Dificultad progresiva
    [SerializeField] private float initialSpeed = 6f;
    [SerializeField] private float maxSpeed = 11f;
    [SerializeField] private float speedIncreaseRate = 1f; // Cada cuántos segundos sube
    [SerializeField] private float speedIncreaseAmount = 0.2f;

    // Meta: el baño
    [SerializeField] private GameObject bathroomPrefab;
    [SerializeField] private float bathroomSpawnY = -0.2f;
    [SerializeField] private float goalDistance = 400f;

    private readonly List<PatronData> posibles = new List<PatronData>();
    private int tramosSinPatron;   // cuantas veces no hubo ninguno compatible
    private float baseSpeed;      // Velocidad por dificultad, sin modificador
    private float nextSpawnTime;
    private float speedIncreaseTimer;
    private float distance;
    private bool bathroomSpawned;
    private float jugadorX;       // donde espera el dino: desde ahi se mide la llegada

    private int dMin = 1, dMax = 5;   // rango de dificultad vigente (en infinito, sube)

    public float RemainingDistance => Mathf.Max(0f, goalDistance - distance);

    // Modo infinito: no hay baño, la puntuación es lo recorrido
    // Mira primero lo elegido en el menú: el GameManager pregunta en su Start, que puede
    // correr antes que el de aquí (y antes de que AplicarNivel copie la elección)
    public bool Infinito
    {
        get
        {
            var n = NivelElegido.Actual != null ? NivelElegido.Actual : nivel;
            return n != null && n.infinito;
        }
    }
    public float Recorrido => distance;

    // Solo lectura, para el HUD y el arnes de verificacion
    public float MetaTotal => goalDistance;

    // El nivel que se esta jugando: el GameManager lo necesita para guardar el record
    // y las estrellas en la ranura correcta
    public NivelData Nivel => nivel;

    void Start()
    {
        AplicarNivel();
        var jugador = FindFirstObjectByType<PlayerController>();
        jugadorX = jugador != null ? jugador.transform.position.x : -4f;
        baseSpeed = initialSpeed;
        Speed = initialSpeed;
        // Los static sobreviven al recargar la escena: hay que limpiarlos a mano
        SpeedFactor = 1f;
        FactorRemaining = 0f;
        FactorLabel = null;
        Detenido = false;
        nextSpawnTime = Time.time + respiroMax;   // un respiro largo antes del primer tramo
    }

    void Update()
    {
        if (!Detenido) speedIncreaseTimer += Time.deltaTime;
        if (speedIncreaseTimer >= speedIncreaseRate)
        {
            baseSpeed = Mathf.Min(baseSpeed + speedIncreaseAmount, maxSpeed);
            speedIncreaseTimer = 0f;
        }

        if (FactorRemaining > 0f)
        {
            FactorRemaining -= Time.deltaTime;
            if (FactorRemaining <= 0f)
            {
                SpeedFactor = 1f;
                FactorLabel = null;
            }
        }

        Speed = Detenido ? 0f : baseSpeed * SpeedFactor;
        distance += Speed * Time.deltaTime;

        if (bathroomSpawned) return;

        if (Infinito) Rampa();
        else if (distance >= goalDistance)
        {
            bathroomSpawned = true;
            if (bathroomPrefab != null) Spawn(bathroomPrefab, spawnPositionX, bathroomSpawnY);
            return;
        }

        if (PausarSpawn || Detenido)
        {
            // al reanudar, un respiro corto antes del primer tramo
            nextSpawnTime = Time.time + respiroMin;
            return;
        }

        if (Time.time >= nextSpawnTime)
            SpawnObstacles();   // el propio tramo decide cuando toca el siguiente
    }

    // El nivel manda sobre los valores del inspector. Sin nivel asignado el juego
    // sigue funcionando con lo que haya en la escena, para no romperlo nunca.
    private void AplicarNivel()
    {
        // Lo que eligio el jugador en el menu manda sobre lo que haya en el inspector.
        // Si no eligio nada (se juega la escena directa desde el editor) se usa el del
        // inspector, para que abrir la escena y darle a play siga funcionando.
        if (NivelElegido.Actual != null) nivel = NivelElegido.Actual;

        if (nivel == null)
        {
            Aguante.Multiplicador = 1f;
            Debug.LogWarning("ObstacleSpawner sin NivelData: usando los valores de la escena.");
            return;
        }

        // En infinito la barra no juega (es el clásico puro): multiplicador 0, no baja
        Aguante.Multiplicador = nivel.infinito ? 0f : nivel.aguanteMultiplicador;
        dMin = nivel.dificultadMin;
        dMax = nivel.dificultadMax;

        goalDistance = nivel.distanciaMeta;
        initialSpeed = nivel.velocidadInicial;
        maxSpeed = nivel.velocidadMaxima;
        speedIncreaseRate = nivel.segundosPorSubida;
        speedIncreaseAmount = nivel.subidaVelocidad;
        respiroMin = nivel.respiroMin;
        respiroMax = nivel.respiroMax;
    }

    // Modo infinito: la dificultad tiene que seguir subiendo con la distancia, o a los
    // 500 m ya no pasa nada nuevo. Sube el rango de tramos y baja el respiro; la velocidad
    // máxima NO sube, porque el validador espacia los tramos para 11 m/s y más rápido
    // dejaría de garantizar que todo se puede pasar.
    private void Rampa()
    {
        float p = Mathf.Clamp01(distance / Mathf.Max(1f, nivel.metrosRampa));
        dMin = Mathf.RoundToInt(Mathf.Lerp(nivel.dificultadMin, nivel.dificultadMinFinal, p));
        dMax = Mathf.RoundToInt(Mathf.Lerp(nivel.dificultadMax, nivel.dificultadMaxFinal, p));
        respiroMin = Mathf.Lerp(nivel.respiroMin, nivel.respiroMinFinal, p);
        respiroMax = Mathf.Lerp(nivel.respiroMax, nivel.respiroMaxFinal, p);
    }

    // Suelta un tramo entero, no un obstaculo suelto. El tiempo hasta el siguiente
    // depende del LARGO del tramo, que es lo que impide que se encimen.
    private void SpawnObstacles()
    {
        var p = ElegirPatron();
        if (p == null)
        {
            tramosSinPatron++;
            nextSpawnTime = Time.time + respiroMin;   // reintentar pronto
            return;
        }

        // El borde derecho del tramo medido en METROS DE LLEGADA, no en posicion: el
        // offsetX de un patron significa "cuanto despues del inicio del tramo le llega
        // esto al dino". Para la bola, que rueda a 1.5x, posicion y llegada no son lo
        // mismo: puesta 10 m DETRAS del triplay lo adelantaba y llegaba antes (medido:
        // triplay 2.18 s, bola 2.06 s). Por eso se coloca por llegada.
        //
        // PatronData.Largo tampoco sirve: es el mayor offsetX e ignora el ancho del
        // ultimo, asi que un andamio de 4.5 m al final dejaba caer el tramo siguiente
        // encima.
        float derecha = 0f;
        float acelera = 1f;   // el mayor factor de las zonas del tramo que aceleran
        foreach (var e in p.entradas)
        {
            if (e == null || e.prefab == null) continue;
            var zona = e.prefab.GetComponentInChildren<SpeedZone>(true);
            if (zona != null && zona.Factor > acelera) acelera = zona.Factor;

            float f = FactorDe(e.prefab);
            // Que recorra f veces la distancia para tardar lo mismo en llegar
            float x = jugadorX + f * (spawnPositionX + e.offsetX - jugadorX);
            // La altura y el tipo salen del ORIGINAL; lo que se crea puede ser su variante
            // de escenario (mismo collider, otro dibujo)
            var inst = Spawn(nivel != null ? nivel.Sustituir(e.prefab) : e.prefab, x, AlturaDe(e.prefab));

            foreach (var c in inst.GetComponentsInChildren<Collider2D>())
            {
                // Pasar el borde derecho a metros de llegada: lo que va mas rapido
                // ocupa menos tiempo, asi que su ancho cuenta dividido por f
                float llegada = e.offsetX + (c.bounds.max.x - x) / f;
                if (llegada > derecha) derecha = llegada;
            }
        }
        derecha += spawnPositionX;   // volver a la escala que usa el calculo de abajo

        // El respiro se mide en SEGUNDOS de reaccion, pero se materializa como DISTANCIA
        // y el mundo acelera mientras esa distancia viaja. Trazarla con maxSpeed hace que
        // el hueco siga durando el respiro pedido incluso a toda velocidad; trazarla con
        // la velocidad actual lo encogia hasta 6/11 de lo pedido.
        float vel = Mathf.Max(0.1f, Speed);
        // Si el tramo trae algo que acelera (piso mojado x1.4, taco x1.35), el jugador
        // puede llegar al hueco yendo más rápido que maxSpeed, y el mismo hueco en metros
        // dura menos: con respiro 0.85 s y x1.4 quedaban 0.61 s, menos que un salto (D9).
        float hueco = Random.Range(respiroMin, respiroMax) * maxSpeed * acelera;
        nextSpawnTime = Time.time + (derecha - spawnPositionX + hueco) / vel;
    }

    // Un tramo vale si TODOS sus obstaculos estan abiertos por distancia y permitidos
    // por el roster, y si su dificultad cae en el rango del nivel.
    // Tramos que tienen que salir primero, en orden, saltándose el azar y los filtros. Lo
    // usa el tutorial del nivel 1: para enseñar a saltar y agacharse necesita que lleguen
    // un bloque y un triplay, no lo que toque.
    private readonly Queue<PatronData> forzados = new Queue<PatronData>();
    public void Forzar(params PatronData[] tramos)
    {
        foreach (var t in tramos) if (t != null) forzados.Enqueue(t);
    }

    private PatronData ElegirPatron()
    {
        if (forzados.Count > 0) return forzados.Dequeue();
        if (patrones == null || patrones.Length == 0) return null;

        posibles.Clear();
        foreach (var p in patrones)
        {
            if (p == null || p.entradas == null || p.entradas.Length == 0) continue;
            if (p.dificultad < dMin || p.dificultad > dMax) continue;

            bool vale = true;
            foreach (var e in p.entradas)
            {
                if (e == null || e.prefab == null) { vale = false; break; }
                var t = TipoDe(e.prefab);
                if (t == null || distance < t.minDistance) { vale = false; break; }
                if (nivel != null && !nivel.Permite(e.prefab)) { vale = false; break; }
            }
            if (vale) posibles.Add(p);
        }
        if (posibles.Count == 0) return null;

        // Rescate: con la barra baja, si hay algún tramo con Pepto, sale uno de esos.
        // Sin esto la barra era una lotería (D14): la simulación mostró que un jugador
        // perfecto perdía por pura mala suerte cuando tocaban pocos tramos con Pepto.
        // Sigue habiendo que cogerlo y esquivar los tacos: el rescate da la oportunidad,
        // no la victoria.
        if (Aguante.Fraccion < umbralRescate)
        {
            conPepto.Clear();
            foreach (var p in posibles) if (TraePepto(p)) conPepto.Add(p);
            if (conPepto.Count > 0) return conPepto[Random.Range(0, conPepto.Count)];
        }
        return posibles[Random.Range(0, posibles.Count)];
    }

    private readonly List<PatronData> conPepto = new List<PatronData>();
    private readonly Dictionary<PatronData, bool> traePepto = new Dictionary<PatronData, bool>();

    // Un tramo "trae Pepto" si alguna de sus piezas sube la barra. Se calcula una vez por
    // tramo: mirar los componentes de los prefabs en cada spawn sería trabajo repetido.
    private bool TraePepto(PatronData p)
    {
        if (traePepto.TryGetValue(p, out bool si)) return si;
        si = false;
        foreach (var e in p.entradas)
        {
            if (e == null || e.prefab == null) continue;
            var z = e.prefab.GetComponentInChildren<SpeedZone>(true);
            if (z != null && z.AguanteDelta > 0f) { si = true; break; }
        }
        traePepto[p] = si;
        return si;
    }

    private ObstacleType TipoDe(GameObject prefab)
    {
        if (obstacleTypes == null) return null;
        foreach (var t in obstacleTypes) if (t != null && t.prefab == prefab) return t;
        return null;
    }

    private float AlturaDe(GameObject prefab)
    {
        var t = TipoDe(prefab);
        return t != null ? t.spawnY : 0f;
    }

    // Cuanto mas rapido que el mundo viaja este obstaculo. Solo la bola de cemento
    // rueda mas rapido; todo lo demas va a la velocidad del mundo.
    private static float FactorDe(GameObject prefab)
    {
        var bola = prefab.GetComponent<RollingBall>();
        return bola != null ? bola.SpeedMultiplier : 1f;
    }

    // Para diagnostico: cuantas veces no hubo ningun tramo compatible
    public int TramosSinPatron => tramosSinPatron;

    private GameObject Spawn(GameObject prefab, float x, float y)
    {
        var go = Instantiate(prefab, new Vector3(x, y, 0f), Quaternion.identity, container);
        // Sin esto, Collider2D.bounds devuelve la posicion vieja de fisica y el borde
        // derecho del tramo sale mal.
        Physics2D.SyncTransforms();
        return go;
    }
}
