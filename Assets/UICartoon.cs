using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Las piezas de interfaz del juego, en un solo sitio. Lo usan tanto el selector de
// niveles en ejecución como los comandos del editor que montan la escena, así que el
// estilo no se puede desincronizar entre una pantalla y otra: si cambia el labio de un
// botón, cambia en todas.
//
// Las reglas de forma y la paleta están explicadas en la skill `interfaz-cartoon`.
// Resumen de por qué se ve cartoon y no plano: contorno oscuro y gordo en todo, volumen
// por bandas planas (nunca degradados) y esquinas redondas generosas.
public static class UICartoon
{
    public static readonly Color AmarilloObra   = Hex(0xF2B21C);
    public static readonly Color NaranjaObra    = Hex(0xE8792B);
    public static readonly Color MarronBorde    = Hex(0x2B1D12);
    public static readonly Color CremaCartel    = Hex(0xFFF3D6);
    public static readonly Color ConcretoClaro  = Hex(0x8C877E);
    public static readonly Color ConcretoOscuro = Hex(0x4A453E);
    public static readonly Color VerdeAbierto   = Hex(0x3FA14A);
    public static readonly Color RojoAlerta     = Hex(0xC0392B);

    // El labio de un botón es su base oscurecida. Calcularlo en vez de elegirlo a ojo
    // mantiene la familia de colores unida cuando se añade un color nuevo.
    public const float FactorLabio = 0.62f;

    public static Color Labio(Color c) =>
        new Color(c.r * FactorLabio, c.g * FactorLabio, c.b * FactorLabio, c.a);

    public static Color Hex(int rgb) => new Color(
        ((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f);

    // --- piezas ---

    public static RectTransform Rect(string nombre, Transform padre)
    {
        var go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        return (RectTransform)go.transform;
    }

    public static void Estirar(RectTransform rt, float margen = 0f)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(margen, margen);
        rt.offsetMax = new Vector2(-margen, -margen);
    }

    public static Image Capa(Transform padre, string nombre, Sprite sp, Color color,
                             Vector2 desplazamiento = default)
    {
        var rt = Rect(nombre, padre);
        Estirar(rt);
        rt.offsetMin += desplazamiento;
        rt.offsetMax += desplazamiento;
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sp;
        img.color = color;
        // Sliced es la mitad que se olvida: sin esto el border del sprite se ignora y
        // las esquinas se deforman, dejando contornos de grosor distinto en cada pieza.
        img.type = Image.Type.Sliced;
        return img;
    }

    public static TextMeshProUGUI Texto(Transform padre, string nombre, string texto,
                                        float tam, Color color, TMP_FontAsset fuente,
                                        bool contorno = false, Material materialContorno = null)
    {
        var rt = Rect(nombre, padre);
        Estirar(rt);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        if (fuente != null) t.font = fuente;
        t.text = texto;
        t.fontSize = tam;
        t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        // Si el texto captura el toque, el botón de debajo no se entera y parece roto
        t.raycastTarget = false;
        if (contorno)
        {
            // El material compartido (Assets/Fonts/LilitaOne Contorno.mat) es el bueno:
            // un solo asset para todos los textos con contorno. El otro camino crea una
            // instancia de material por texto, que no se guarda con la escena.
            if (materialContorno != null) t.fontSharedMaterial = materialContorno;
            else
            {
                t.fontMaterial.EnableKeyword("OUTLINE_ON");
                t.outlineWidth = 0.25f;
                t.outlineColor = MarronBorde;
            }
        }
        return t;
    }

    // Un cartel de tres capas: labio (base oscurecida, desplazado hacia abajo), cara y
    // contorno. Es la pieza base de botones y paneles; devuelve la imagen de la cara.
    public static Image Cartel(Transform padre, string nombre, Sprite panel, Sprite borde,
                               Color baseColor, out RectTransform raiz)
    {
        raiz = Rect(nombre, padre);
        Capa(raiz, "Labio", panel, Labio(baseColor), new Vector2(0f, -12f));
        var cara = Capa(raiz, "Cara", panel, baseColor);
        Capa(raiz, "Contorno", borde, MarronBorde).raycastTarget = false;
        return cara;
    }

    // Un botón es un cartel que se pulsa. El Button y su targetGraphic van en la CARA,
    // para que el resaltado al pulsar afecte a lo que el ojo lee como la superficie.
    public static Button Boton(Transform padre, string nombre, Sprite panel, Sprite borde,
                               Color baseColor, out RectTransform cara)
    {
        var img = Cartel(padre, nombre, panel, borde, baseColor, out var raiz);
        cara = (RectTransform)img.transform;
        var btn = raiz.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(() => Sonido.Tocar(Sonido.Efecto.Boton));
        return btn;
    }
}
