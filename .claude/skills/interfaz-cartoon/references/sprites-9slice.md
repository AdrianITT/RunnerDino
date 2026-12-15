# Sprites de interfaz generados por código

El proyecto no tiene assets de UI y no hace falta pedirlos: un rectángulo redondeado con
contorno es una textura que se genera en el editor. Esto evita depender de arte externo
para cada panel y garantiza que el grosor del contorno sea idéntico en todas las piezas.

## Por qué 9-slice y no una textura por tamaño

Un sprite normal estirado a un panel de 1900 px deforma las esquinas: el contorno sale
fino en los lados y gordo en las puntas. El 9-slice divide el sprite en nueve zonas y
solo estira el centro y los lados, dejando las cuatro esquinas intactas.

Para que Unity lo haga hacen falta **dos** cosas, y olvidar la segunda es el error
habitual:

1. El sprite tiene que tener `border` (en el importador o al crearlo con
   `Sprite.Create`), con un margen mayor que el radio de la esquina más el contorno.
2. El `Image` que lo usa tiene que tener `type = Image.Type.Sliced`. Si se queda en
   `Simple`, el border se ignora y vuelve la deformación.

## Receta: rectángulo redondeado con contorno

Genera un PNG en `Assets/Art/UI/` y lo deja importado como sprite con su border puesto.
Un solo sprite sirve para todo: el color se pone en el `Image`, no en la textura, así que
se genera **blanco** y se tiñe.

```csharp
using System.IO;
using UnityEngine;
using UnityEditor;

internal class CommandScript : IRunCommand
{
    // lado del PNG, radio de la esquina y grosor del contorno, en pixeles de textura
    const int LADO = 96;
    const int RADIO = 28;
    const int BORDE = 8;

    public void Execute(ExecutionResult result)
    {
        var tex = new Texture2D(LADO, LADO, TextureFormat.RGBA32, false);
        var px = new Color32[LADO * LADO];

        for (int y = 0; y < LADO; y++)
        for (int x = 0; x < LADO; x++)
        {
            float d = DistanciaAlBorde(x, y);
            Color32 c;
            if (d < 0f)                 c = new Color32(0, 0, 0, 0);          // fuera
            else if (d < BORDE)         c = new Color32(0, 0, 0, 255);        // contorno
            else                        c = new Color32(255, 255, 255, 255);  // relleno
            px[y * LADO + x] = c;
        }
        tex.SetPixels32(px);
        tex.Apply();

        Directory.CreateDirectory("Assets/Art/UI");
        string ruta = "Assets/Art/UI/Panel.png";
        File.WriteAllBytes(ruta, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(ruta);

        // El border es lo que hace que funcione el 9-slice. Tiene que ser MAYOR que
        // radio + contorno, o la esquina entra en la zona estirable y se deforma.
        var imp = (TextureImporter)AssetImporter.GetAtPath(ruta);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.filterMode = FilterMode.Point;        // pixel art: sin suavizado
        imp.mipmapEnabled = false;
        imp.alphaIsTransparency = true;
        int b = RADIO + BORDE + 2;
        imp.spriteBorder = new Vector4(b, b, b, b);
        imp.SaveAndReimport();

        result.Log("generado " + ruta + " con border " + b);
    }

    // Distancia al borde de la forma: negativa fuera, positiva dentro.
    // En las esquinas se mide contra el centro del arco; en los lados, al lado.
    float DistanciaAlBorde(int x, int y)
    {
        float cx = Mathf.Clamp(x + 0.5f, RADIO, LADO - RADIO);
        float cy = Mathf.Clamp(y + 0.5f, RADIO, LADO - RADIO);
        float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
        float fuera = Mathf.Sqrt(dx * dx + dy * dy);          // 0 salvo en esquinas
        if (fuera > 0.001f) return RADIO - fuera;             // esquina
        return Mathf.Min(Mathf.Min(x + 0.5f, LADO - 0.5f - x),
                         Mathf.Min(y + 0.5f, LADO - 0.5f - y));
    }
}
```

**Por qué `FilterMode.Point`**: el resto del juego es pixel art. Con filtrado bilineal el
contorno sale medio difuso y choca con los sprites del dino.

**Por qué blanco y no del color final**: un `Image` multiplica el sprite por su `color`,
así que un sprite blanco sirve para las ocho entradas de la paleta. Pero ojo: eso tiñe
también el contorno. Para tener contorno oscuro y relleno de color hacen falta **dos
Images superpuestos** (ver abajo) o un sprite con el contorno ya en su canal.

## El botón con labio, en tres capas

Es el patrón que da el volumen sin degradados. De atrás hacia delante:

1. **Sombra/labio**: `Image` con el sprite redondeado, color = base × 0.62, desplazado
   10 px hacia abajo.
2. **Cara**: `Image` con el mismo sprite, color = base.
3. **Texto**: `TextMeshProUGUI` centrado, con `raycastTarget = false`.

El `Button` y su `targetGraphic` van en la **cara**, no en el labio, para que el resaltado
al pulsar afecte a lo que el ojo lee como la superficie.

Para el contorno: genera una segunda variante del sprite *solo contorno* (relleno
transparente en vez de blanco) y pónla como una cuarta capa encima, teñida de
`MarronBorde`. Sale más barato que meter el contorno en cada sprite de color.

## Cinta de peligro

Diagonales amarillo/marrón, tileable en horizontal. La clave es que el patrón se repita
con el ancho: usa `Image` con `type = Tiled` y el sprite en modo `Repeat`.

```csharp
int ancho = 64, alto = 48, franja = 16;
var tex = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
var amarillo = new Color32(242, 178, 28, 255);
var marron = new Color32(43, 29, 18, 255);
for (int y = 0; y < alto; y++)
for (int x = 0; x < ancho; x++)
{
    // (x + y) hace la diagonal; dividir por la franja da el grosor de la raya
    bool oscura = (((x + y) / franja) % 2) == 0;
    tex.SetPixel(x, y, oscura ? (Color)marron : (Color)amarillo);
}
```

Con `wrapMode = TextureWrapMode.Repeat` y `Image.Type.Tiled` la cinta se extiende a
cualquier ancho sin estirarse. Si sale estirada en vez de repetida, es que el `Image`
quedó en `Simple`.
