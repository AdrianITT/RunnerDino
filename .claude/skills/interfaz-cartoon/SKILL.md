---
name: interfaz-cartoon
description: El estilo visual de la interfaz de RunnerDino (pixel-art con aire cartoon de obra) y cómo construirla en Unity desde el MCP. Úsala SIEMPRE que se toque cualquier pantalla, menú, HUD, botón, cartel, barra o texto del juego — el selector de niveles, la pantalla de inicio, el final de partida, la pantalla de historia, el HUD de distancia o de aguante — y también cuando el usuario diga que algo "se ve soso", "no convence", "parece de programador", "más cartoon", "más bonito" o pida rediseñar una pantalla. La paleta y las reglas de forma están aquí: no inventes colores nuevos ni uses el estilo por defecto de Unity, porque una pantalla gris con botones planos rompe un juego cuyo arte es un dinosaurio albañil.
---

# La interfaz de RunnerDino

El juego es un dino albañil con apuro de baño, en pixel art que tira a cartoon. La
interfaz tiene que parecer **parte de la obra**: cartelería de construcción, cinta de
peligro, señales atornilladas. Si una pantalla parece un formulario, está mal.

## Lo que hace que se vea cartoon y no plano

Cuatro cosas, por orden de impacto. Si solo puedes hacer dos, haz las dos primeras.

1. **Contorno oscuro y gordo en todo.** Es lo que más separa "cartoon" de "UI por
   defecto". Nada flota sin borde: paneles, botones y carteles llevan un contorno de
   `#2B1D12` de 8-10 px (sobre el canvas de referencia 1920×1080).
2. **Volumen por bandas planas, nunca degradados.** Un botón es color base + una banda
   más oscura abajo (su "labio"). Eso lo hace parecer pulsable sin sombras suaves, que
   en pixel art se ven sucias.
3. **Esquinas redondas y generosas.** Radio 24-32 px. Las esquinas vivas leen como
   software; las redondas, como juguete.
4. **Imperfección a mano.** Rotar los carteles ±2° y alternar el signo entre vecinos.
   Un cartel perfectamente alineado parece una celda de tabla.

Y una regla negativa que importa: **cero transparencias a medias ni blurs**. Si hace
falta tapar el juego detrás, se tapa con un panel opaco con su contorno, no con un velo.

## Paleta

No inventes colores. Si hace falta uno nuevo, sale de oscurecer o aclarar uno de estos.

| Nombre | Hex | Para qué |
|---|---|---|
| `AmarilloObra` | `#F2B21C` | acentos, cinta de peligro, lo que tiene que gritar |
| `NaranjaObra` | `#E8792B` | botón principal, el que quieres que se pulse |
| `MarronBorde` | `#2B1D12` | **todos** los contornos y el texto sobre claro |
| `CremaCartel` | `#FFF3D6` | fondo de carteles, texto sobre oscuro |
| `ConcretoClaro` | `#8C877E` | superficies neutras |
| `ConcretoOscuro` | `#4A453E` | labios y bandas inferiores de lo neutro |
| `VerdeAbierto` | `#3FA14A` | nivel desbloqueado, confirmar |
| `RojoAlerta` | `#C0392B` | perder, peligro, cancelar |

El labio de un botón es su color base multiplicado por **0.62**. No lo elijas a ojo:
calcularlo mantiene la familia de colores unida.

## Tipografía

**Lilita One** (`Assets/Fonts/LilitaOne SDF.asset`, licencia OFL incluida en la misma
carpeta). Es gorda y redondeada, que es lo que el texto necesita para leerse cartoon; la
`LiberationSans` que trae TextMesh Pro por defecto es una sans fina que hace que cualquier
pantalla parezca un formulario.

- **Contorno con el material compartido** `Assets/Fonts/LilitaOne Contorno.mat`
  (contorno `MarronBorde` + sombra dura hacia abajo, sin desenfoque). Se asigna con
  `fontSharedMaterial`, no tocando `fontMaterial`: eso último crea una instancia por texto
  que no se guarda con la escena. `UICartoon.Texto(..., contorno: true, materialContorno)`
  ya lo hace bien.
- **No le pongas negrita** (`FontStyles.Bold`): Lilita ya es gorda y la negrita falsa de TMP
  la emborrona.
- **Antes de escribir un carácter raro, comprueba que la fuente lo tiene**:
  `fa.HasCharacters(texto, out var faltan, true, true)`. Ya verificados: á é í ó ú ü ñ ¡ ¿
  y sus mayúsculas. Los símbolos (★ ☆ 🔒) **no** están en ninguna de las dos fuentes: se
  dibujan como sprites (ver `references/sprites-9slice.md`).
- El font asset es **dinámico**: genera los glifos al usarse, así que los remates de
  historia nuevos no requieren regenerar el atlas.

## Cómo se arma una pantalla

El orden importa porque cada capa tapa a la anterior:

1. **Fondo**: un `Image` opaco a pantalla completa. Si la pantalla es un menú, usa el
   arte de obra que ya existe (`Assets/Art/Fondos/Fondo_Obra_Cercano.png`) oscurecido a
   un 45% de brillo, no un color liso. Ya está pagado y ambienta gratis.
2. **Cinta de peligro** arriba y abajo: una banda de 48 px con diagonales amarillo/marrón.
   Es la firma visual del juego y cuesta una textura generada.
3. **Título**: grande, `CremaCartel`, con contorno marrón (TMP: `outlineWidth` 0.25,
   `outlineColor` `MarronBorde`). Si cabe, pon el dino al lado — el sprite ya existe.
4. **Contenido**: los carteles o botones.
5. **Pie**: lo secundario (volver, borrar progreso) en pequeño y en `ConcretoClaro`.

## Tamaños que funcionan en móvil

El canvas es `ScaleWithScreenSize` con referencia 1920×1080, así que todo se piensa en
esas unidades.

- Un botón que se toca con el pulgar: **mínimo 180×180**. Por debajo de eso falla en
  teléfono aunque en el editor se vea bien.
- Separación entre botones: **28 px o más**, o se pulsa el de al lado.
- Texto que hay que leer en marcha: **44 px o más**.
- Nada a menos de **40 px** del borde de la pantalla (notches y esquinas redondeadas).

## Los sprites redondeados se generan por código

No hay assets de UI en el proyecto y no hace falta pedirlos: un rectángulo redondeado
con contorno se genera con una textura y se marca para 9-slice. La receta completa, lista
para pegar en `Unity_RunCommand`, está en **`references/sprites-9slice.md`**. Léela antes
de crear cualquier panel o botón.

Lo importante de entender: el 9-slice es lo que permite que **un solo sprite** sirva para
un panel de 1900 px y para un botón de 200 px sin deformar las esquinas. Sin el `border`
puesto en el sprite, Unity estira las esquinas y el contorno sale de grosores distintos
en cada elemento, que es exactamente el aspecto "hecho a la carrera".

## Trampas del MCP de Unity al crear UI

Estas cuestan media hora cada vez. Las de la escena y los prefabs están en la skill
`unity-mcp`; estas son solo de interfaz.

- **`Image` es ambiguo** en `Unity_RunCommand`: el envoltorio choca con `Unity.AI.Image`.
  Empieza siempre con `using UIImage = UnityEngine.UI.Image;`.
- **Sin `EventSystem` los botones se ven pero no responden.** Compruébalo antes de dar
  nada por roto: `FindFirstObjectByType<EventSystem>()` y que tenga un
  `InputSystemUIInputModule` (este proyecto usa el Input System nuevo, no el viejo).
- **El texto se come el clic.** Pon `raycastTarget = false` en cada `TextMeshProUGUI` que
  esté dentro de un botón, o el texto intercepta el toque y el botón no se entera.
- **Un `GameObject` inactivo no lo encuentra `GameObject.Find`.** Para comprobar botones
  que arrancan ocultos usa `Resources.FindObjectsOfTypeAll<Button>()` y descarta los que
  tengan `gameObject.scene.name == null` (esos son assets, no escena).
- **Crear UI en play mode no se guarda.** Sal de play antes de montar nada, y termina con
  `EditorSceneManager.MarkSceneDirty` + `SaveOpenScenes`.
- **`GridLayoutGroup` manda sobre el `RectTransform` de sus hijos.** Si pones tamaños a
  mano en los hijos y no se respetan, es esto: el tamaño se cambia en `cellSize`.
- **Para texto, hereda la fuente que ya hay** (`FindFirstObjectByType<TextMeshProUGUI>().font`)
  en vez de dejar la que Unity ponga por defecto, o una pantalla saldrá con otra tipografía.

## Arte generado por IA para la interfaz

El emblema (`Assets/Art/UI/Emblema.png`) y el dino de apuro (`Dino_Apuro.png`) vienen de
Google Flow sobre magenta. Dos reglas que no son las del resto de sprites:

- **Filtrado bilineal + mipmaps, no `Point`.** No son pixel art de rejilla real: salen a
  2752 px y se muestran a ~400. Con `Point` se ven dentadas.
- **Los píxeles transparentes van rellenos del marrón del contorno, no del magenta.** El
  filtrado bilineal mezcla el color de los píxeles transparentes con sus vecinos, y con
  magenta sale un halo rosa en todo el borde.

## Animar sin vídeo

Para que algo se mueva en el menú usa `AnimacionMenu` (modos `Apuro` y `Latido`) en vez
de pedir un clip: un vídeo generado hace temblar el pixel art y pesa en el móvil. Ojo con
el tiempo: cualquier animación de menú tiene que usar `Time.unscaledDeltaTime`, porque el
menú congela el mundo con `timeScale = 0`.

## Comprobar que quedó bien

Que compile no dice nada de cómo se ve. Captura la pantalla de verdad:
`Unity_Camera_Capture` en play mode, con el menú abierto. Si no puedes capturar, al menos
registra por código el color, el tamaño y la posición de cada pieza y compáralos con lo
que dice esta skill.

Y mira el resultado con ojo crítico antes de darlo por bueno: ¿hay contorno en todo?
¿se distingue de un vistazo lo pulsable de lo bloqueado? ¿cabe en una pantalla de
teléfono apaisada sin que nada se corte?
