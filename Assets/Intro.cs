using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// La introducción: viñetas de cómic antes del nivel 1 (los tacos del lonche, la panza
// que ruge, "el baño está allá, al otro lado de la obra"). Sale sola la PRIMERA vez que
// se juega el nivel 1 y se puede volver a ver desde el botón HISTORIA del menú.
//
// Se ve con el menú abierto, que tiene el tiempo en pausa: por eso todo va con tiempo
// no escalado. La interfaz se arma en código con UICartoon, como la rejilla de niveles,
// para que el estilo no se pueda desincronizar del resto.
public class Intro : MonoBehaviour
{
    [SerializeField] private Sprite[] vinetas;
    [SerializeField, TextArea] private string[] textos;   // uno por viñeta; vacío = sin cartel
    [SerializeField] private TMP_FontAsset fuente;
    [SerializeField] private Material materialContorno;
    [SerializeField] private Sprite spritePanel;
    [SerializeField] private Sprite spriteBorde;
    [Tooltip("Si no se toca, la viñeta avanza sola. La última espera al toque: es el arranque.")]
    [SerializeField] private float segundosPorVineta = 5f;

    const float Fundido = 0.35f;   // la viñeta aparece desde el fondo
    const float Bloqueo = 0.3f;    // toques ignorados al cambiar: un doble toque no se salta una
    const float Zoom = 0.06f;      // acercamiento lento, para que la imagen fija no se sienta muerta

    private RectTransform pantalla, rtImagen, rtCartel;
    private Image imagen;
    private TextMeshProUGUI texto, pista;
    private int indice;
    private float desde;
    private Action alTerminar;

    public bool Reproduciendo => pantalla != null && pantalla.gameObject.activeSelf;

    public void Reproducir(Action alTerminar)
    {
        this.alTerminar = alTerminar;
        if (vinetas == null || vinetas.Length == 0) { Terminar(); return; }
        if (pantalla == null) Construir();
        transform.SetAsLastSibling();          // por encima del menú
        pantalla.gameObject.SetActive(true);
        Mostrar(0);
    }

    private void Mostrar(int i)
    {
        indice = i;
        desde = Time.unscaledTime;
        imagen.sprite = vinetas[i];
        string t = textos != null && i < textos.Length ? textos[i] : "";
        texto.text = t;
        rtCartel.gameObject.SetActive(!string.IsNullOrEmpty(t));
        pista.text = i == vinetas.Length - 1 ? "Toca para empezar" : "Toca para seguir";
    }

    private void Avanzar()
    {
        if (Time.unscaledTime - desde < Bloqueo) return;
        if (indice + 1 < vinetas.Length) Mostrar(indice + 1);
        else Terminar();
    }

    // Saltar cuenta como vista: quien la salta no quiere que vuelva a salir sola
    private void Terminar()
    {
        Progreso.IntroVista = true;
        if (pantalla != null) pantalla.gameObject.SetActive(false);
        var a = alTerminar;
        alTerminar = null;
        a?.Invoke();
    }

    void Update()
    {
        if (!Reproduciendo) return;
        float t = Time.unscaledTime - desde;

        imagen.color = new Color(1f, 1f, 1f, Mathf.Clamp01(t / Fundido));
        float k = Mathf.Clamp01(t / segundosPorVineta);
        rtImagen.localScale = Vector3.one * (1f + Zoom * k);

        // El cartel entra con rebote, un poco después de la imagen
        float p = Mathf.Clamp01((t - 0.15f) / 0.3f);
        const float c = 1.7f;
        float e = 1f + (c + 1f) * Mathf.Pow(p - 1f, 3) + c * Mathf.Pow(p - 1f, 2);
        rtCartel.localScale = Vector3.one * e;

        // La pista parpadea suave para que se note sin estorbar
        pista.alpha = 0.55f + 0.45f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 2.5f));

        if (t >= segundosPorVineta && indice < vinetas.Length - 1) Mostrar(indice + 1);
    }

    private void Construir()
    {
        var raiz = (RectTransform)transform;
        UICartoon.Estirar(raiz);

        pantalla = UICartoon.Rect("Pantalla", raiz);
        UICartoon.Estirar(pantalla);
        var fondo = pantalla.gameObject.AddComponent<Image>();
        fondo.color = UICartoon.MarronBorde;   // las franjas si la pantalla no es 16:9
        // Toda la pantalla es el botón de avanzar. Un Button y no leer el puntero a mano,
        // para que el toque en SALTAR no cuente también como avanzar.
        var avanzar = pantalla.gameObject.AddComponent<Button>();
        avanzar.targetGraphic = fondo;
        avanzar.transition = Selectable.Transition.None;
        avanzar.onClick.AddListener(Avanzar);
        pantalla.gameObject.AddComponent<RectMask2D>();   // el zoom no se sale del marco

        rtImagen = UICartoon.Rect("Imagen", pantalla);
        UICartoon.Estirar(rtImagen);
        imagen = rtImagen.gameObject.AddComponent<Image>();
        imagen.preserveAspect = true;
        imagen.raycastTarget = false;

        var cara = UICartoon.Cartel(pantalla, "Cartel", spritePanel, spriteBorde,
                                    UICartoon.CremaCartel, out rtCartel);
        rtCartel.anchorMin = new Vector2(0.14f, 0.05f);
        rtCartel.anchorMax = new Vector2(0.86f, 0.19f);
        rtCartel.offsetMin = Vector2.zero;
        rtCartel.offsetMax = Vector2.zero;
        foreach (var g in rtCartel.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
        texto = UICartoon.Texto(cara.transform, "Texto", "", 58f, UICartoon.MarronBorde, fuente);
        UICartoon.Estirar((RectTransform)texto.transform, 22f);
        texto.enableAutoSizing = true;
        texto.fontSizeMin = 30f;
        texto.fontSizeMax = 58f;

        pista = UICartoon.Texto(pantalla, "Pista", "", 32f, UICartoon.CremaCartel, fuente,
                                true, materialContorno);
        var rtPista = (RectTransform)pista.transform;
        rtPista.anchorMin = new Vector2(0.55f, 0.20f);
        rtPista.anchorMax = new Vector2(0.86f, 0.26f);
        rtPista.offsetMin = Vector2.zero;
        rtPista.offsetMax = Vector2.zero;
        pista.alignment = TextAlignmentOptions.Right;

        var saltar = UICartoon.Boton(pantalla, "Saltar", spritePanel, spriteBorde,
                                     UICartoon.AmarilloObra, out var caraSaltar);
        var rtSaltar = (RectTransform)saltar.transform;
        rtSaltar.anchorMin = new Vector2(0.85f, 0.87f);
        rtSaltar.anchorMax = new Vector2(0.97f, 0.96f);
        rtSaltar.offsetMin = Vector2.zero;
        rtSaltar.offsetMax = Vector2.zero;
        UICartoon.Texto(caraSaltar, "Texto", "SALTAR", 40f, UICartoon.MarronBorde, fuente);
        saltar.onClick.AddListener(Terminar);

        pantalla.gameObject.SetActive(false);
    }
}
