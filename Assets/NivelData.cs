using UnityEngine;

// Un nivel de la campaña, como archivo de datos.
// El catálogo de obstáculos (alturas, agrupables, desde qué metro) sigue en el
// ObstacleSpawner porque esas alturas salen de la geometría de la escena y son
// iguales en todos los niveles. Aquí solo se dice QUÉ se habilita y con qué números.
[CreateAssetMenu(fileName = "Nivel_00", menuName = "RunnerDino/Nivel")]
public class NivelData : ScriptableObject
{
    [Header("Identidad")]
    public int numero = 1;
    public string titulo = "Nivel 1";

    [Header("Meta")]
    public float distanciaMeta = 400f;

    [Header("Velocidad del mundo")]
    public float velocidadInicial = 6f;
    public float velocidadMaxima = 11f;
    public float segundosPorSubida = 1f;
    public float subidaVelocidad = 0.2f;

    [Header("Ritmo")]
    [Tooltip("Pausa entre tramo y tramo, en segundos. Es la palanca de dificultad más fuerte: " +
             "menos respiro cuesta más que ir más rápido. Nunca menos que el vuelo del salto " +
             "(~0.75 s) + margen: el validador lo comprueba.")]
    public float respiroMin = 0.85f;
    public float respiroMax = 1.6f;

    [Header("Patrones")]
    [Tooltip("Rango de dificultad de los tramos que puede usar este nivel.")]
    [Range(1, 5)] public int dificultadMin = 1;
    [Range(1, 5)] public int dificultadMax = 3;

    [Header("Aguante")]
    [Tooltip("Multiplica la bajada base de la barra (Aguante.bajadaPorSegundo). <1 da más " +
             "margen. No se ajusta a ojo: lo calcula RunnerDino > Calibrar aguante (D4).")]
    public float aguanteMultiplicador = 1f;

    // Tres estrellas independientes (D17): llegar, RÁPIDO y AGUANTE. Las dos últimas
    // las calcula RunnerDino > Calibrar estrellas; no se ajustan a ojo.
    [Header("Estrellas")]
    [Tooltip("Estrella RÁPIDO: tiempo <= TiempoNeutro x esto.")]
    [UnityEngine.Serialization.FormerlySerializedAs("margenTresEstrellas")]
    public float margenRapido = 1.00f;
    [Tooltip("Estrella AGUANTE: llegar con la barra a esta fracción o más (0-1).")]
    [Range(0f, 1f)] public float barraEstrella = 0.3f;

    // Cuánto dura este nivel en una carrera NEUTRA: la curva de velocidad sin zonas.
    // NO es un mínimo. El jugador no puede correr más que el mundo, pero sí puede
    // cambiar la velocidad DEL MUNDO: el piso mojado acelera y la arena frena. Medido
    // con el bot: ganó en 39.6 s donde la carrera neutra son 42.3 s.
    // Por eso las estrellas se miden como "cuánto bajaste de lo neutro", y los márgenes
    // van por debajo de 1. Calcularlo evita ajustar a mano dos números en cada nivel.
    public float TiempoNeutro
    {
        get
        {
            const float dt = 0.02f;
            float t = 0f, d = 0f, v = velocidadInicial, desdeSubida = 0f;
            while (d < distanciaMeta && t < 600f)
            {
                d += v * dt;
                t += dt;
                desdeSubida += dt;
                if (desdeSubida >= segundosPorSubida)
                {
                    desdeSubida -= segundosPorSubida;
                    v = Mathf.Min(v + subidaVelocidad, velocidadMaxima);
                }
            }
            return t;
        }
    }

    [Header("Historia (se muestra al ganar el nivel)")]
    [TextArea(2, 5)]
    [Tooltip("El remate: qué sale mal al llegar al baño. Borrador en HISTORIA.md.")]
    public string historia = "";
    [Tooltip("Ilustración de la escena. Si falta, la pantalla usa una imagen por defecto.")]
    public Sprite imagenHistoria;

    // Lo aplica Escenario.cs. Todo vacío / blanco / 0 = la obra de siempre, así los niveles
    // que no lo tocan se quedan igual.
    [Header("Escenario (niveles de andamios)")]
    [Tooltip("Sprite del suelo. Vacío = el piso de obra. Debe tener el mismo ancho de tramo " +
             "que el actual (GroundScroller adelanta un tramo fijo).")]
    public Sprite piso;
    public Color tintePiso = Color.white;
    [Tooltip("Sprite del fondo. Vacío = la ciudad de siempre.")]
    public Sprite fondo;
    public Color tinteFondo = Color.white;
    [Tooltip("Cuánto se baja el fondo (unidades, negativo = más abajo). Bajar la ciudad es " +
             "lo que da sensación de altura: se ve desde el andamio.")]
    public float alturaFondo = 0f;
    [Tooltip("Multiplica el tamaño del fondo. 0 o 1 = el de siempre. Los fondos de andamio " +
             "se agrandan para cubrir todo el alto de pantalla (se ven a través del suelo).")]
    public float escalaFondo = 0f;
    [Tooltip("Color del cielo (fondo de cámara) que asoma por encima. Alfa 0 = no tocar.")]
    public Color cielo = new Color(0f, 0f, 0f, 0f);

    [Header("Grúa (escena corta a mitad del nivel)")]
    [Tooltip("En qué metro la grúa sube al dino. 0 = no hay grúa en este nivel.")]
    public float metroGrua = 0f;
    public Sprite pisoTrasGrua;
    public Color tintePisoTrasGrua = Color.white;
    public Sprite fondoTrasGrua;
    public Color tinteFondoTrasGrua = Color.white;
    [Tooltip("alturaFondo después de la grúa (absoluta, no se suma a la anterior).")]
    public float alturaFondoTrasGrua = 0f;
    public Color cieloTrasGrua = new Color(0f, 0f, 0f, 0f);

    // Mismo obstáculo, otro dibujo: en los andamios el bloque es un bote de pintura, el
    // montículo un tablón suelto y la viga una lona. El reemplazo es una COPIA del prefab
    // original con el mismo collider, así que los tramos validados siguen valiendo sin
    // tocarlos y no se suma un tipo nuevo al sorteo. El roster se escribe con los
    // ORIGINALES.
    [System.Serializable]
    public class Sustitucion
    {
        public GameObject original;
        public GameObject reemplazo;
    }
    [Header("Sustituciones (mismo collider, otro dibujo)")]
    public Sustitucion[] sustituciones;

    public GameObject Sustituir(GameObject prefab)
    {
        if (sustituciones != null)
            foreach (var s in sustituciones)
                if (s != null && s.original == prefab && s.reemplazo != null) return s.reemplazo;
        return prefab;
    }

    [Header("Roster")]
    [Tooltip("Qué obstáculos puede usar este nivel. VACÍO = todos los del catálogo.")]
    public GameObject[] roster;

    [Header("Modo infinito")]
    [Tooltip("Sin baño: se corre hasta chocar y la puntuación es la distancia. Como el dino " +
             "del navegador. La dificultad y el respiro van de los valores de arriba a los " +
             "'final' a lo largo de metrosRampa.")]
    public bool infinito;
    public float metrosRampa = 1500f;
    [Range(1, 5)] public int dificultadMinFinal = 4;
    [Range(1, 5)] public int dificultadMaxFinal = 5;
    [Tooltip("Nunca por debajo del vuelo del salto + 0.05 (D9); lo comprueba el validador.")]
    public float respiroMinFinal = 0.85f;
    public float respiroMaxFinal = 1.3f;

    public bool Permite(GameObject prefab)
    {
        if (roster == null || roster.Length == 0) return true;   // vacío = todos
        foreach (var p in roster)
            if (p == prefab) return true;
        return false;
    }
}
