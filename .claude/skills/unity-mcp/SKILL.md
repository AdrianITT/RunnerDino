---
name: unity-mcp
description: >
  Cómo cambiar la escena, los prefabs y la UI de RunnerDino desde el editor con el MCP
  de Unity (Unity_RunCommand), y las trampas que cuestan media hora cada vez. Úsala
  SIEMPRE antes de escribir un Unity_RunCommand que cree o modifique algo: prefabs,
  objetos de escena, componentes, campos del inspector, Canvas o UI. También cuando el
  MCP falle con "Unity not detected", cuando un script nuevo no aparezca en Unity, o
  cuando un comando no compile por nombres de tipo ambiguos. Para probar el juego
  CORRIENDO, usa la skill `verify` en su lugar.
---

# Tocar Unity desde el MCP

`Unity_RunCommand` compila y ejecuta C# dentro del editor. Es la vía para todo cambio
estructural: no hace falta pedirle al usuario que le dé clic a un menú.

## Gotcha #1 — Unity no hace nada sin foco

Es el que más tiempo cuesta porque no parece un error. Sin foco el editor **no
recompila** y en play mode **no avanza frames** (medido: 2 frames en 60 segundos).

```powershell
$t = Get-Process -Name Unity | Where-Object { $_.MainWindowTitle -like '*RunnerDino*' } | Select-Object -First 1
$null = (New-Object -ComObject WScript.Shell).AppActivate($t.Id)
```

**Usa el Id del proceso, no el título**: `AppActivate('Unity')` "funciona" sin error pero
no le da el foco (pasó: 105 frames en 90 s creyendo que estaba enfocado). Comprobación
fiable desde C#: `UnityEditorInternal.InternalEditorUtility.isApplicationActive`.

**Si `AppActivate` no basta** (pasa con VS Code delante: Windows bloquea el cambio de
ventana), esto sí trae Unity al frente (probado 2026-12-02):

```powershell
Add-Type @'
using System; using System.Runtime.InteropServices;
public class Foco {
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int n);
  [DllImport("user32.dll")] public static extern void keybd_event(byte k, byte s, uint f, UIntPtr e);
}
'@
$h = (Get-Process -Name Unity | Where-Object { $_.MainWindowTitle -like '*RunnerDino*' } | Select-Object -First 1).MainWindowHandle
[Foco]::keybd_event(0x12,0,0,[UIntPtr]::Zero); [Foco]::keybd_event(0x12,0,2,[UIntPtr]::Zero)   # Alt
$null = [Foco]::ShowWindow($h, 9); [Foco]::SetForegroundWindow($h)
```

**Play mode sin foco sí avanza** si antes se pone `Application.runInBackground = true`.
Para ver el juego en ese caso, las capturas de pantalla del escritorio no sirven (sale
VS Code): usa una sonda temporal con `ScreenCapture.CaptureScreenshot("Temp/cap/...")`,
creada con `DontDestroyOnLoad` ANTES de `SceneManager.LoadScene` (si se crea después,
la recarga la destruye antes de su Start). `Temp/` no lo importa Unity.

`AppActivate` devuelve `False` a veces aunque funcione. **Comprueba por efecto**, nunca
por el valor de retorno: compara la fecha de `Library/ScriptAssemblies/Assembly-CSharp.dll`
contra la del `.cs` que tocaste.

Para esperar la compilación sin bloquearte, lanza un `until` en segundo plano:

```bash
until [ "$(stat -c %Y Library/ScriptAssemblies/Assembly-CSharp.dll)" -gt "$(stat -c %Y Assets/TuScript.cs)" ]; do sleep 3; done
```

## Gotcha #2 — "Unity not detected"

Casi siempre significa **recarga de dominio en curso** (acabas de escribir o borrar un
`.cs`), no que Unity se haya caído. Espera a que recompile y reintenta el mismo comando.
Si dudas, `tasklist | grep -i unity.exe` confirma que sigue vivo.

## Gotcha #3 — colisiones de nombres en el namespace del wrapper

El MCP envuelve tu código en `namespace Unity.AI.Assistant.Agent.Dynamic.Extension.Editor`,
donde algunos tipos se resuelven mal:

- `Image` → choca con `Unity.AI.Image`. Usa `using UIImage = UnityEngine.UI.Image;`
- `System.Diagnostics.Process` → no está referenciado en ese ensamblado. Haz el trabajo
  desde PowerShell en vez de desde C#.

El wrapper también **duplica las clases anidadas** fuera de `CommandScript` y provoca
errores raros. No anides clases: usa parámetros sueltos o métodos aparte.

## Editar prefabs

```csharp
var go = PrefabUtility.LoadPrefabContents(path);
// ...cambios...
PrefabUtility.SaveAsPrefabAsset(go, path);
PrefabUtility.UnloadPrefabContents(go);   // no se te olvide
```

Para crear uno nuevo, copia el base en vez de construirlo a mano:
`AssetDatabase.CopyAsset("Assets/Prefabs/Obstacle.prefab", path)`.

## Campos privados del inspector

Casi todo en este proyecto es `[SerializeField] private`. Se escriben con
`SerializedObject`, no por asignación:

```csharp
var so = new SerializedObject(componente);
so.FindProperty("spawnY").floatValue = 1.2f;
so.ApplyModifiedProperties();
```

En arrays, `FindPropertyRelative` para los campos de cada elemento. Para leerlos en
ejecución, reflexión con `BindingFlags.NonPublic | BindingFlags.Instance`.

## Guardar

Termina siempre con:

```csharp
EditorSceneManager.MarkSceneDirty(algo.gameObject.scene);
EditorSceneManager.SaveOpenScenes();
```

**Lo que no guardes se pierde al entrar y salir de play mode**, porque la escena recarga
desde disco. Esa es la razón de que los objetos de apoyo haya que recrearlos.

**Y al revés: un objeto de apoyo creado en modo edición SIGUE en la escena al salir de
play**, y el siguiente `SaveScene` (por cualquier otro motivo) lo guarda. Pasó con un
contador de diagnóstico que recargaba la escena: guardado dentro, cada recarga traía uno
nuevo que volvía a recargar, en bucle a 2 fps. Los objetos de prueba, mejor añadirlos
**ya en play mode** (`AddComponent` desde un comando, que desaparece al salir), y si no,
borrarlos antes de cualquier guardado.

## Medir en play mode

- **No toques `.cs` con el juego corriendo**: Unity puede recompilar en caliente y las
  estáticas de la prueba se pierden. Escribe todo antes, o sal de play.
- El editor corre a ~500 fps y entre dos comandos del MCP pasan ~1000 frames: para ver
  algo fotograma a fotograma (un salto, una animación) hace falta una sonda dentro del
  juego que registre en una lista estática **por tiempo**, no por frames, y leerla después.

## Play mode

- `EnterPlaymode()` no es inmediato: el comando termina antes de que `isPlaying` sea
  true. Separa "salir" y "entrar" en llamadas distintas.
- Al salir, la escena vuelve a como estaba en disco.

## Limpieza

Si creaste objetos temporales (`__TEMPLATES`, `__AUTOPILOT`) o scripts de prueba,
bórralos y vuelve a guardar. Comprobación rápida de que el proyecto quedó sano:
`ObstaclesContainer` con **0 hijos** y **11 tipos** en el spawner.

## Lo que el MCP no puede

`Unity_AssetGeneration_GenerateAsset` existe pero la cuenta no tiene suscripción de
Unity AI (`NoSubscription` en los logs). El arte hay que traerlo de fuera.

## Gotcha #5 — el `??` de C# no sirve con componentes de Unity

`GetComponent<T>() ?? go.AddComponent<T>()` **no funciona**: Unity devuelve un objeto
"null falso" que no es `null` de C#, así que `??` nunca dispara y luego revienta con
`MissingComponentException`. Siempre comprobación explícita:

```csharp
var sr = t.GetComponent<SpriteRenderer>();
if (sr == null) sr = t.gameObject.AddComponent<SpriteRenderer>();
```

## Gotcha #6 — `AssetDatabase.DeleteAsset` abre un diálogo

Falla con *"User interactions are not supported for MCP tool calls"*. Borra con
`File.Delete` desde fuera de Unity (Bash) y deja que Unity lo note solo. Lo mismo vale
para cualquier API que pueda abrir un modal.

## Procesar imágenes sin dependencias

No hay PIL ni numpy, pero Unity puede con todo: `Texture2D.LoadImage` lee JPG/PNG,
se procesan los píxeles y `EncodeToPNG` escribe el resultado.

**Trampa gorda:** `LoadImage` de un **JPG** deja la textura en **RGB24, sin canal alfa**.
Poner `alpha = 0` no hace nada y los píxeles salen negros opacos. Hay que copiar los
píxeles a una `Texture2D(w, h, TextureFormat.RGBA32, false)` propia y trabajar ahí.

Para quitar un fondo de color: saca la clave de las **esquinas de esa misma imagen**
(no un color fijo) y compara con distancia **por canal** (`max(|dr|,|dg|,|db|)`), no
con una fórmula de tono. Con un umbral de ~50 se quita el fondo magenta y sobrevive un
objeto rosa como el Dino Pepto, que con una fórmula de "magentez" se borraba solo.
Ojo con los fondos que no son uniformes (un cielo magenta sobre tierra): ahí la clave
sale solo de las esquinas de arriba.

## Auditoría de escena: valores de referencia

Si algo "se movió y no se sabe cómo regresarlo", compara contra esto. Son los valores
correctos de `SampleScene` (verificados 2026-11-03):

| Objeto | Posición | Escala | Notas |
|---|---|---|---|
| `Main Camera` | (0, 0, −10) | 1 | ortho 5 → ve 20 × 10 |
| `Player` | (−4, −0.53, 0) | (0.5, 0.89, 1) | hijo `Vista` con `DinoSprite` |
| `Ground` | (2.77, −4.48, 0) | (39.73, 6.96, 1) | borde superior y = **−0.982**, hijo `Vista` con `Piso` |
| `FondoCiudad` | (0, 2.62, 10) | 1.042 | `Parallax` factor **0.18**, sortingOrder −50 |
| `CapaPeones` | (0, −0.17, 5) | 0.351 | `Parallax` factor **0.40**, sortingOrder −45 |
| `ObstaclesContainer` | (0, 0, 0) | 1 | 11 tipos, `Nivel_01`, **0 hijos** en reposo |

Objetos raíz esperados (12): Main Camera · Global Light 2D · Player · Ground ·
GameManager · ObstaclesContainer · UIManager · GroundScroller · Canvas · EventSystem ·
FondoCiudad · CapaPeones.

`UIManager` y `GroundScroller` como objetos raíz están **vacíos** (solo Transform): son
residuos del proyecto original, no estorban. El componente `GroundScroller` real vive
en `Ground`.

**Señal de alarma: cualquier prefab de obstáculo suelto en la raíz.** Los genera el
spawner; uno puesto a mano se queda quieto con su collider que mata. Ojo con arrastrar
un prefab a la escena sin querer — y si se arrastra el hijo en vez de la raíz, queda
un collider sin su script ni su movimiento.

**Dos copias de una capa de parallax** (`FondoCiudad_b`, `CapaPeones_b`) solo deben
existir durante Play: las crea el script. Si aparecen guardadas en la escena, bórralas.

**Un obstáculo colocado a mano en la escena** aparece en TODOS los niveles, delante del dino.
Ya pasó con una viga sobrante. `Assets/Editor/RevisionEscena.cs` cancela el Play si encuentra
uno activo; si lo ves saltar, no lo desactives: borra el objeto que selecciona.

**`SpriteRenderer` en modo `Tiled` (o `Sliced`) sobre un objeto con escala**: al cambiar el
modo, Unity convierte el tamaño en escala por su cuenta. Configura `drawMode` y `size`
PRIMERO y pon `localScale = Vector3.one` DESPUÉS, o el collider del mismo objeto se estira
con esa escala (le pasó al cable de la viga: mataba hasta 27.9 sobre el suelo).
