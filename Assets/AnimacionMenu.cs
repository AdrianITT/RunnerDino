using UnityEngine;
using UnityEngine.UI;

// Animación del menú hecha por código en vez de con un vídeo.
//
// Un clip generado no servía: el vídeo redibuja los píxeles en cada fotograma y el pixel
// art "tiembla", pesa en el móvil y no se puede retocar. Esto son unas pocas líneas sobre
// una imagen fija, se ajusta desde el inspector y no pesa nada.
//
// Usa tiempo NO escalado a propósito: el menú congela el mundo con Time.timeScale = 0, y
// con el tiempo normal el dino se quedaría quieto justo en la única pantalla donde se ve.
public class AnimacionMenu : MonoBehaviour
{
    public enum Modo { Apuro, Latido }

    [SerializeField] private Modo modo = Modo.Apuro;

    [Header("Apuro: el baile de las ganas")]
    [SerializeField] private float saltosPorSegundo = 3.2f;
    [SerializeField] private float alturaSalto = 14f;       // px del canvas de referencia
    [SerializeField] private float aplastado = 0.06f;       // squash al tocar el suelo
    [SerializeField] private float balanceo = 4f;           // grados, de un pie al otro

    [Header("Apuro: gotas de sudor")]
    [SerializeField] private Sprite spriteGota;
    [SerializeField] private float gotasPorSegundo = 1.8f;
    [SerializeField] private Vector2 origenGota = new Vector2(0.42f, 0.86f);   // cabeza, en fracción de la imagen

    [Header("Latido: el emblema respira")]
    [SerializeField] private float pulso = 0.035f;
    [SerializeField] private float pulsosPorSegundo = 1.1f;
    [SerializeField] private float giro = 2f;

    private RectTransform rt;
    private Vector2 posBase;
    private float reloj, proximaGota;

    void Awake()
    {
        rt = (RectTransform)transform;
        posBase = rt.anchoredPosition;
    }

    void OnDisable()
    {
        // Devolverlo a su sitio, o al volver al menú arrancaría desde una pose a medias
        rt.anchoredPosition = posBase;
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        reloj += dt;

        if (modo == Modo.Latido) { Latir(); return; }

        // Saltito: |sen| da un rebote que siempre vuelve al suelo, como botar en el sitio
        float fase = reloj * saltosPorSegundo * Mathf.PI;
        float salto = Mathf.Abs(Mathf.Sin(fase));
        rt.anchoredPosition = posBase + new Vector2(0f, salto * alturaSalto);

        // Squash al tocar suelo (salto ~ 0), stretch en el aire. El pivote va en los pies,
        // así se aplasta contra el suelo en vez de encogerse hacia el centro.
        float s = (1f - salto) * aplastado;
        rt.localScale = new Vector3(1f + s, 1f - s, 1f);

        // Peso de un pie a otro, a la mitad de ritmo que el salto
        rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(fase * 0.5f) * balanceo);

        if (spriteGota != null && reloj >= proximaGota)
        {
            Gota();
            proximaGota = reloj + 1f / Mathf.Max(0.1f, gotasPorSegundo) * Random.Range(0.7f, 1.3f);
        }
    }

    private void Latir()
    {
        float f = Mathf.Sin(reloj * pulsosPorSegundo * Mathf.PI * 2f);
        float esc = 1f + f * pulso;
        rt.localScale = new Vector3(esc, esc, 1f);
        rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(reloj * pulsosPorSegundo * Mathf.PI) * giro);
    }

    // Una gota sale disparada de la cabeza, cae con gravedad y se desvanece
    private void Gota()
    {
        var go = new GameObject("Gota", typeof(RectTransform), typeof(Image), typeof(GotaSudor));
        var g = (RectTransform)go.transform;
        g.SetParent(rt, false);
        g.anchorMin = g.anchorMax = origenGota;
        g.sizeDelta = new Vector2(34f, 34f);
        var img = go.GetComponent<Image>();
        img.sprite = spriteGota;
        img.raycastTarget = false;

        float lado = Random.value < 0.5f ? -1f : 1f;
        go.GetComponent<GotaSudor>().Lanzar(new Vector2(lado * Random.Range(90f, 180f), Random.Range(160f, 260f)));
    }
}
