using UnityEngine;

// Capa de fondo que se desplaza a una fracción de la velocidad del mundo.
//
// Crea sola las copias que hagan falta, ESPEJADAS de forma alterna: así el borde
// derecho de una encaja con el de la siguiente y no se ve costura, aunque la imagen
// no sea tileable de origen.
//
// Cuántas copias NO se puede dar por supuesto. Con dos, en el momento en que la
// primera salta al final, la segunda solo cubre un ancho de imagen desde el borde
// izquierdo de la cámara: si la cámara es más ancha que la imagen, el resto queda
// al descubierto y se ve el color de fondo (se veía un destello azul). La tira
// completa tiene que medir al menos lo que ve la cámara MÁS un ancho de imagen,
// que es lo que ocupa la pieza que está viajando.
public class Parallax : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float factor = 0.15f;

    private Transform[] piezas;
    private float ancho, camIzq, tira;

    void Start()
    {
        var sr = GetComponent<SpriteRenderer>();
        ancho = sr.bounds.size.x;
        if (ancho <= 0.001f) { enabled = false; return; }

        var cam = Camera.main;
        float anchoCam = cam.orthographicSize * cam.aspect * 2f;
        camIzq = cam.transform.position.x - anchoCam * 0.5f;

        // Par, para que el espejado alterno siga encajando al dar la vuelta
        int n = Mathf.CeilToInt((anchoCam / ancho + 1f) * 0.5f) * 2;
        n = Mathf.Max(2, n);

        piezas = new Transform[n];
        piezas[0] = transform;
        for (int i = 1; i < n; i++)
        {
            var copia = Instantiate(gameObject, transform.parent);
            copia.name = name + "_" + i;
            Destroy(copia.GetComponent<Parallax>());     // la copia no se gestiona a si misma
            copia.GetComponent<SpriteRenderer>().flipX = (i % 2 == 0) == sr.flipX;
            piezas[i] = copia.transform;
        }

        // Arrancar pegadas al borde izquierdo de la cámara: si se centran en 0 queda un
        // hueco a la izquierda, porque todas juntas se extienden hacia la derecha.
        for (int i = 0; i < n; i++)
            piezas[i].position = new Vector3(
                camIzq + ancho * (0.5f + i), piezas[i].position.y, piezas[i].position.z);

        tira = ancho * n;
    }

    // Cambio de escenario en caliente (la grúa). Afecta a todas las copias.
    // Ojo: si el sprite nuevo tiene otro ancho, la tira quedaría con huecos; por ahora
    // solo se usa con el mismo sprite (bajar la ciudad y teñirla).
    public void Cambiar(Sprite sprite, Color tinte, float y)
    {
        if (piezas == null) return;
        foreach (var t in piezas)
        {
            var sr = t.GetComponent<SpriteRenderer>();
            if (sprite != null) sr.sprite = sprite;
            sr.color = tinte;
            t.position = new Vector3(t.position.x, y, t.position.z);
        }
    }

    void Update()
    {
        float d = ObstacleSpawner.Speed * factor * Time.deltaTime;
        for (int i = 0; i < piezas.Length; i++)
        {
            var t = piezas[i];
            t.position += Vector3.left * d;
            // la pieza que ya salió del todo por la izquierda se va al final de la tira
            if (t.position.x + ancho * 0.5f < camIzq)
                t.position += Vector3.right * tira;
        }
    }
}
