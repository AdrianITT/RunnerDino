# Historial de cambios — RunnerDino

Entradas de la más reciente a la más antigua. Formato: fecha · qué cambió · por qué.

## 2026-12-14 — Repositorio propio en GitHub

Hasta hoy no había respaldo: el único git tenía la raíz en `D:\` (el disco entero) y
sin commits. Creado `.git` en la carpeta del proyecto (el de `D:\` lo verá como un repo
anidado, no estorba) y subido a https://github.com/AdrianITT/RunnerDino, rama `main`.
- `.gitignore` de Unity: fuera Library, Temp, Logs, UserSettings, Builds (APK de 73 MB),
  archivos de Visual Studio, `.utmp/` y `.claude/settings.local.json`.
- Primer commit: 587 archivos (Assets ~82 MB, ninguno pasa de 20 MB). Revisado antes de
  subir que no hubiera claves: solo campos vacíos de ProjectSettings.
- Entran las skills del proyecto (`.claude/skills`) y la bitácora.
- **Ya se puede borrar `RunnerSetup.cs` y `_Recovery` con red**: si algo sale mal, se
  recupera del historial.

## 2026-12-02 — Obstáculos de andamio como sustituciones, y el dino guía del tutorial

**Sustituciones, no tipos nuevos.** Ya había 11 tipos (por encima del tope de ~8) y 33
tramos validados contra sus colliders. Así que los 3 obstáculos nuevos son **copias de
prefabs existentes con el mismo collider y otro dibujo**, que el spawner usa en los
niveles que lo piden (`NivelData.sustituciones` + `Sustituir()`; en `SpawnObstacles` la
altura y el tipo salen del ORIGINAL y se instancia la variante). Ventajas: los tramos
siguen validados sin tocarlos, el sorteo no se diluye y el roster se sigue escribiendo
con los originales. Niveles 6-10:
- Bloque (0.6×0.6) → **BotePintura**: el dibujo coincide exacto con la caja (−0.98..−0.38);
  el charco se sale plano a la derecha, sin peligro.
- MonticuloArena (1.2×0.45) → **TablonSuelto** (versión de tubos amarillos): mismo
  ancho; la punta sube 0.24 por encima de la caja (a favor del jugador). En un andamio
  no hay arena.
- Viga (2.0×0.3 + cable) → **Lona** (versión amarilla): el borde de la tela = borde de
  abajo de la viga; solo los flecos cuelgan 0.15 más. Cae y rebota igual (HangingBeam).
- La `Vista` compensa la escala de su caja para salir a tamaño de PPU. **Ojo:** la
  primera vez multipliqué por la escala de la raíz cuando la caja ES la raíz y salieron
  a 0.6×; corregido con `1/escala del padre`.
- Nivel 1 sin sustituciones (comprobado: Bloque → Bloque).

**`Dino_Senala.png`** (la imagen extra, uso a criterio): **guía del tutorial**. Asoma a
la izquierda del cartel cuando el juego se congela, señalando hacia donde llega el
obstáculo, con un balanceo leve de impaciencia. Primera colocación tapaba "Baño: N m";
bajado.

Probado con capturas: los tres obstáculos quietos delante del dino en el nivel 8, el
bote saliendo en juego real, y el tutorial congelado con el guía. Marca de "tutorial
visto" restaurada a su valor (falso).
Trampa de la herramienta: con VS Code delante, `AppActivate` no trae Unity y no
recompila. Funcionó `keybd_event(Alt)` + `SetForegroundWindow` (user32).

## 2026-12-02 — Arte de andamios montado (suelo, fondos, gancho, dino colgado)

El usuario generó 11 imágenes con los prompts de `PROMPTS_ANDAMIOS.md`. Procesadas en
Unity (clave magenta de las esquinas de arriba, distancia por canal 0.30, halo en dos
pasadas) y guardadas como PNG:
- **`PisoAndamio.png`**: UN tramo entre dos postes (x 342→574, 232 px; postes medidos
  cada 229-232 px, cara de los tablones recta en la fila 108). PPU 362.5 calculado con la
  escala real del piso (1.9399) para que **4 tramos = 4.966 = lo que GroundScroller
  adelanta de golpe**: el salto del scroll no se ve. Debajo de los tablones es
  transparente: se ve la ciudad a través de los tubos (queda muy bien).
  **El modo Tiled del SpriteRenderer NO sirvió**: con el padre escalado no uniforme
  (Ground 39.7×6.96) dibujaba un solo tramo aunque `size` dijera 20.48. Solución:
  `Escenario` pone ~33 tramos como hijos de `Ground/Vista` y apaga el renderer viejo.
- **Fondos** `Fondo_Andamio_Media` (6-9) y `Fondo_Andamio_Alto` (tras la grúa y 10),
  1376×768 como la ciudad, así que `Parallax.Cambiar` vale. Agrandados ×1.30
  (`NivelData.escalaFondo`, nuevo) para cubrir los 10 u de pantalla, porque ahora se ven
  también por debajo del suelo.
- **`GanchoGrua.png`** (PPU 700, pivote en el fondo del gancho) + cable rectangular del
  mismo color (#5F4E3E) que sube hasta fuera de pantalla.
- **`Dino_Colgado.png`** (PPU 480, 1.24 u de alto). Traía su propio gancho pequeño: se
  borró (rectángulo + píxeles grises) y el pivote se puso donde agarraba, así el gancho
  grande cae justo ahí y tapa el resto que quedó. En la escena, al engancharlo se
  esconde el dino normal (`Player/Vista`) y el colgado va de hijo del gancho, con un
  balanceo de ±4°. Colocado para que los pies queden en el suelo: el cambio no salta.
- Probado en Play con capturas (sonda con `ScreenCapture`, porque Windows no deja traer
  Unity al frente): suelo y fondo medio, gancho agarrando, fondo alto tras la grúa,
  aterrizaje. Sin errores en consola.
- Sin montar: obstáculos (bote, tablón ×2, lona ×2) y una imagen del dino señalando
  que no estaba en los prompts.

## 2026-12-02 — Niveles de andamios (6-10) y escena de la grúa, con arte provisional

Opción (a) elegida por el usuario. Prototipo vertical borrado (script, escena, botón).
- **`NivelData`** gana un bloque "Escenario": `piso`, `fondo`, tintes, `alturaFondo`
  (cuánto se baja la ciudad), `cielo` (color de cámara), y un bloque "Grúa":
  `metroGrua` + escenario de después. Todo vacío/blanco/0 = la obra de siempre:
  comprobado que los niveles 1, 5 e infinito leen blanco y 0 (Unity respeta los
  inicializadores de campo en assets viejos).
- **`Escenario.cs`** (objeto `Escenario` en la escena) lo aplica en **Awake**, antes del
  Start de `Parallax`, para que las copias del fondo nazcan ya cambiadas.
- **La altura sin arte nuevo:** bajar la ciudad. 6: −1.5 · 7: −2.5 · 8: −3.5 ·
  9: −3.5 → −6 tras la grúa · 10: −6. El hueco de arriba se pinta del color de la
  franja superior de `Fondo_Ciudad` (#FB826E, medido en la imagen) para que no se vea
  borde. Suelo teñido color madera (provisional).
- **Grúa (nivel 9, metro 275 = mitad):** 30 m antes deja de salir nada
  (`ObstacleSpawner.PausarSpawn`); al llegar espera a que no quede nada delante del
  dino; entonces `ObstacleSpawner.Detenido` (velocidad 0, no sube la dificultad), sin
  control (`PlayerController` lo trata como la pausa), aguante congelado, el cronómetro
  no cuenta (estrellas justas). Baja el gancho, sube con el dino con un vaivén, fuera de
  pantalla cambia el fondo, lo baja al suelo y se va. Dura **4.3 s**. Gancho hecho de
  rectángulos (provisional).
- Probado en Play con una copia del nivel 9 con la grúa a los 25 m: durante la grúa
  mundo parado, aguante ×0 y gancho presente; después todo restaurado (aguante ×1.58,
  el del nivel 9) y **el salto justo después sube 1.95 u**, lo normal. Capturas
  revisadas del nivel 6 (ciudad baja, se pierde la valla) y del 1 (sin cambios).

## 2026-12-02 — Prueba completa del prototipo vertical… y descartado

Prueba automática en Play, con entrada real inyectada (teclado y ratón como dedo):
menú → ESCALADA carga la escena; A/D y flechas cambian de carril sin salirse; espacio y
tocar dan impulso (3.5 → 9 u/s); deslizar ±200 px cambia de carril y un toque con 30 px
de temblor no; quieto muere chocando (35.7 m) y se congela con cartel; muerto no
responde; OTRA VEZ reinicia limpio; barra a cero pierde; NIVELES vuelve al menú. Piloto
sin impulso: 5/6 ganadas en 25.7 s, aguante final 84-99 % → **la barra no aprieta nada**
(los Pepto la rellenan). Un "fallo" del impulso repetido era de la medición (la ventana
pillaba la cola del primer impulso), no del juego.
Al ver el resultado el usuario decidió **no seguir con el vertical y volver a la
opción (a)**, escena corta de la grúa. Ver TAREAS.

## 2026-12-02 — Prototipo del tramo vertical (escalada por la grúa)

El usuario probó la APK 1.2 en su celular: todo bien. Decidió que los niveles 6-10 son
de andamios y que la subida por la grúa es un **tramo vertical de verdad** (opción c),
con 3 carriles y tocar = impulso. Primero un solo nivel de prueba.
- **Escena aparte `Escalada`** (añadida al build) con un solo objeto que monta todo en
  `Start()`: mástil, ciudad abajo, dino, HUD, cartel de final. Escena aparte y no un modo
  dentro de `SampleScene` porque es una prueba: todo lo vertical (cámara que sube, carriles,
  caída) choca con supuestos del juego horizontal (cámara fija, suelo único, X fija).
- **Sin física de Unity**: rectángulos comparados a mano. Con 3 carriles y una docena
  de objetos es más simple y no hay contactos que parpadeen (ver el bug del salto).
- Control: deslizar ±60 px = carril (se decide al pasar el umbral, sin esperar a soltar);
  soltar sin deslizar = impulso (9 u/s durante 0.28 s, espera 0.7 s). Teclado: A/D,
  flechas, espacio.
- Filas de bloques y bolas que caen; siempre queda un carril libre. Con la altura: filas
  más juntas (6 → 3.8 u), más filas de 2 bloques (15 % → 60 %), bolas (0 → 35 %, caen
  1.5×) y caída más rápida. Dino Pepto (+25) en un carril libre el 18 % de las filas.
  Meta 90 m. Aguante: misma bajada base (1.4/s), contador propio.
- Botón amarillo ESCALADA en el menú (derecha, bajo HISTORIA); el primer sitio tapaba
  el título. NIVELES desde el final vuelve a `SampleScene`.
- Probado en Play: sin tocar, muere a los 8 m (primer bloque). Con piloto automático que
  solo cambia de carril: **ganó en 25.7 s con aguante 74 %**, 10 cambios. El primer bot
  murió a 40 m por un fallo suyo (no cruzaba dos carriles cuando la fila tapaba dos a la
  misma altura), no del juego. Piloto borrado al terminar.
- APK 1.3 (código 4), ≈7.5 min, 0 errores (solo avisos de shaders de Sentis).
- Lectura: el aguante no aprieta en 90 m y el impulso no es necesario. Se ajusta
  cuando el usuario lo juegue en el móvil, no antes (calibrar contra un bot ya salió mal).

## 2026-11-08 — Deslizar y mantener para seguir agachado (APK 1.2)

El usuario: hay obstáculos en los que hay que estar abajo mucho rato, y en el móvil el
agachado duraba 0.7 s fijos. (Con teclado ya se podía: mantener la flecha. Y bajo un techo
nunca se levanta solo, por `CeilingAbove`; el problema era en tramos de techos seguidos
con huecos entre ellos, o al agacharse antes de tiempo.)
- `PlayerController`: mientras el dedo que deslizó hacia abajo siga en la pantalla, no se
  levanta (`holdingTouch`, igual que `holdingKey`). Al soltar, se levanta si ya pasaron
  los 0.7 s y no hay techo encima.
- Tutorial: el cartel del agachado añade "Sin soltar el dedo, sigues abajo".
- Probado en Play con ratón inyectado: deslizar y mantener 1.5 s → agachado todo el rato y
  de pie al soltar; deslizar y soltar → se levanta solo a los 0.69 s, como antes.
- APK 1.2 (código 3), ≈6.5 min.

## 2026-11-08 — Tutorial del nivel 1 (y APK 1.1)

El usuario probó la APK: faltaba un tutorial y en el móvil no estaba claro cómo saltar
ni agacharse (en el PC se intuye por las teclas; en el teléfono no había ninguna pista).
- **`Tutorial.cs`** (objeto `Tutorial` en el Canvas, justo debajo de la Pausa): en el
  nivel 1, hasta completarlo una vez (`Progreso.TutorialVisto`, clave
  `RD_tutorial_visto`; si mueres a medias vuelve; `Borrar` lo resetea).
- **Fuerza los primeros tramos**: `ObstacleSpawner.Forzar(...)` (cola nueva que salta el
  azar y los filtros): Patron_01 (dos bloques) y Patron_03 (triplay).
- **Congela** el juego (timeScale 0) a 0.32 s del primer bloque y a 0.30 s del triplay,
  con cartel arriba ("¡TOCA LA PANTALLA PARA SALTAR!" / "¡DESLIZA HACIA ABAJO PARA
  AGACHARTE!"; en PC añade espacio / flecha abajo) y un gesto animado: círculo que late o
  flecha que baja (dibujados con Image: la fuente no trae flechas). **Solo sigue con el
  gesto correcto**: el jugador sigue leyendo toques con el tiempo a 0. Un salto en el paso
  de agacharse se anula (lo estrellaría). El segundo bloque lo salta solo el jugador.
  Al final, cartel 3.5 s: "¡ASÍ SE HACE! Llega al baño antes de que se vacíe la barra".
- `Tutorial.Congelado`: la pausa, al acabar su 3-2-1, vuelve a timeScale 0 si se pausó
  en mitad de un paso.
- Probado en Play con ratón inyectado: congela a 0.32 s / 0.29 s; deslizar en el paso
  de saltar no sigue; tocar salta (vy 11) y pasa el bloque; el segundo bloque, saltado a
  mano; tocar en el paso de agacharse no sigue ni salta (vy 0); deslizar agacha y pasa
  el triplay; vivo al final y marcado como visto. Capturas revisadas.
- APK 1.1 (código 2) compilada en ≈10 min en `Builds/DinoRunner.apk`.

## 2026-11-07 — Primera APK para Android

El módulo de Android ya estaba instalado (con SDK, NDK y OpenJDK). Ajustes:
nombre "Dino Runner" (el título completo no cabe bajo el icono), paquete
`com.adrian.dinorunner`, versión 1.0 (código 1), solo horizontal (izquierda y derecha),
icono = `Art/UI/Emblema.png`, IL2CPP + ARM64, mínimo Android 7.1 (API 25).
**Ojo:** cambiar `productName` cambia dónde guarda el editor las PlayerPrefs; el progreso
de pruebas en el editor empezó de cero.
Plataforma cambiada a Android (≈5 min de reimportación) y compilada:
`Builds/DinoRunner.apk`, **71 MB** en disco (el informe dice 1044 MB: es sin comprimir),
≈13 min la primera vez. Las carpetas `*_DoNotShip` y `*_BackUpThisFolder*` junto a la APK
son símbolos de depuración: no se reparten.

## 2026-11-07 — Menú de pausa

El usuario: no había forma de pausar una partida empezada.
- **`Pausa.cs`** (objeto `Pausa` en el Canvas, interfaz en código con UICartoon): botón
  amarillo "II" arriba a la derecha (por encima del cronómetro), solo visible en partida.
  También Escape / P (en Android, el botón "atrás" llega como Escape). Panel con
  CONTINUAR, REINICIAR (recarga con el mismo nivel) y NIVELES.
- **Cuenta 3-2-1 al continuar** (tiempo no escalado): volver de golpe con un obstáculo
  encima sería una muerte que no se pudo evitar.
- **Pausa sola en segundo plano** (`OnApplicationPause`): llamada, cambio de app.
- `Pausa.Activa` (static, se limpia en Awake): `PlayerController` no procesa nada con el
  juego en pausa (Update sigue corriendo con tiempo 0 y el toque quedaba guardado para
  saltar al volver). `GameManager.Terminada` para no pausar una partida acabada.
- **Tocar un botón ya no es un salto.** Antes cualquier toque en pantalla saltaba,
  también el del botón de pausa. Al empezar el toque se mira si cae sobre un control
  (`Selectable`: Button, Slider…); los textos y la barra del HUD no cuentan, tocar encima
  sigue saltando.
- Probado en Play con clics de ratón reales inyectados: clic en II → pausa y vy = 0 (no
  salta), tras la cuenta tampoco salta; clic en el juego → salta (vy 11); Escape pausa;
  en el menú el botón no aparece; tras la cuenta el juego sigue.

## 2026-11-07 — Agachado: 4 cuadros de IA que sí sirven (editando, no generando)

El usuario prefirió dibujos de verdad a mi deformación. Cambio de método en los prompts:
**editar la misma imagen base** ("keep everything identical, change ONLY the legs") en
vez de generar cada cuadro desde cero, y poses exageradas a propósito (zancada larga /
paso con un pie en el aire). Resultado medido antes de montar: pies en zancada separados
~560 px; en los pasos, un solo pie en el suelo; el cuerpo en la misma caja en los 4.
Ciclo: zancada, paso (atrás en el aire), zancada, paso (delante en el aire).
Montaje: las imágenes traen una marca de agua en la esquina de abajo a la derecha; se
ignora una franja de 50 px en los bordes y la clave de color sale de las esquinas de
ARRIBA. Mismo recorte para los 4, PPU 103.4 (el casco mide lo mismo que en tandas
anteriores). Sustituyen a mis 6 cuadros deformados (borrados). Medido en Play: pies a
0.0 px en los 4, alto 0.634 u (antes 0.651).
**Lección para próximas animaciones con IA:** pedir EDICIONES de una sola imagen base,
con la pose exagerada, y medir los pies antes de montarlas.

## 2026-11-07 — Zancada del agachado hecha deformando un solo dibujo

El usuario: "los pies no se mueven al agacharse". Medido sobre los 4 cuadros generados por
IA: el pie de atrás estaba en las mismas columnas (237-338) en los 4 y el de delante casi
igual; lo que más cambiaba era el CUERPO (7-11 %), no las patas (3-7 %). El juego los
alternaba bien; los dibujos eran la misma pose. **Las IA de imagen no dan cuadros de
animación coherentes**: no pedir más.

Primer intento descartado: cortar las patas en piezas y girarlas. La pata de atrás está
fundida con el muslo y la barriga por encima de y≈70, y el corte dejaba bordes rectos.

Lo que quedó: **6 cuadros generados deformando la pose del cuadro 0** (dentro de Unity).
Cada pata se desplaza en horizontal (zancada A = 55 px en el pie) y la que avanza se
levanta (L = 22 px), con fuerza 1 en el pie que se apaga suave (smoothstep) hasta la
cadera (y = 110 px) y máscaras por columnas con borde difuso; la barriga del centro no se
mueve. Sin costuras porque en la cadera la deformación es cero. Las patas van en
contrafase (sin φ / −sin φ). Mismo cuerpo en los 6 cuadros, así que no tiembla.
Asignados a `DinoSprite.agachadoCorrer` (6). La pose base sin deformar está en
`ArteFuente/Dino_Agachado_base.png` (fuera de Assets: Unity no la importa) por si hay que
regenerar con otros valores.
Medido en Play: cuadros 0-5 a ~9 por segundo, pies a 0.0 px en todos; capturas con pies
juntos (cuadro 1) y abiertos (cuadro 4).

## 2026-11-07 — Cuadros de correr agachado

El usuario generó 4 cuadros. Procesados dentro de Unity (no hay PIL): fondo magenta fuera
por la clave de las esquinas, halo quitado, transparentes rellenos de marrón. **Mismo
recorte para los 4** (la unión de sus cajas, 862×495): así conservan la posición relativa
que les dio el generador y los pies quedan en la misma fila en todos, sin temblar al
alternarse. `Assets/Art/Sprites/Dino_AgachadoCorrer_0..3.png`, importados como el agachado
viejo (Point, Tight, sin compresión) con PPU 103.4 para que midan lo mismo (0.651 frente a
0.646 u). Asignados a `DinoSprite.agachadoCorrer`; el trote en código se apaga solo.
Medido en Play: cuadros 0→1→2→3 a ~10 por segundo, pies a 0.0 px del suelo.
Aviso: las patas cambian poco entre los 4 cuadros; queda para que el usuario lo juzgue.
De paso: `enableWordWrapping` (obsoleto) → `textWrappingMode` en `PantallaHistoria`.

## 2026-11-07 — Nada flota sobre el suelo; trote del agachado

El usuario vio una rayita entre los objetos y el piso. Medido leyendo los PNG (pixel opaco
más bajo de cada dibujo, a 108 px por unidad):
- **El dibujo del suelo estaba 0.02 u (≈2 px) por DEBAJO del suelo físico** (línea
  visible −1.002, collider −0.982). Todo lo apoyado en el collider (bloque, arena, taco,
  Pepto, bola, el dino) quedaba flotando. Subida la `Vista` del `Ground` 0.02 u.
- Bloque, arena, taco y Pepto: `Vista` bajada lo justo para quedar 1 px hundidos en la
  línea (se ven plantados). La bola no tiene Vista aparte (gira entera): `spawnY` −0.022.
  Colisiones sin tocar; validador en verde.
- **El dino también flotaba**, por dos motivos: los 6 cuadros de carrera traen 14-16 filas
  transparentes bajo los pies, y la física deja 0.015 u de holgura entre su caja y el
  suelo. `DinoSprite` ahora lo apoya por el vértice más bajo de la malla ajustada del
  sprite (los pies dibujados) y baja el dibujo esa holgura (`holguraSuelo`). Medido en
  Play: 0.0 px en los 6 cuadros y agachado.
- **Agachado**: un solo dibujo, los pies no se mueven. Mientras llegan cuadros propios,
  trote en código (rebote de un 5 % dos veces por ciclo de carrera, pies plantados). Nuevo
  campo `agachadoCorrer` en `DinoSprite`: si tiene cuadros, se animan como la carrera y el
  trote se apaga solo.
- El usuario dio por buenos: niveles, barra, estrellas nuevas, infinito e intro.

## 2026-11-05 — Estrellas nuevas: llegar, RÁPIDO y AGUANTE (D17)

El usuario eligió que la barra cuente. Ahora son tres estrellas independientes:
LLEGASTE (siempre), RÁPIDO (tiempo ≤ `TiempoNeutro × margenRapido`) y AGUANTE (barra al
tocar el baño ≥ `barraEstrella`).
- `NivelData`: `margenTresEstrellas` → `margenRapido` (con `FormerlySerializedAs`, el valor
  se conservó); `margenDosEstrellas` → `barraEstrella`.
- `Progreso`: `EsRapido`, `Aguanto`, `Estrellas(nivel, tiempo, barra)`. Las estrellas
  ahora SÍ se guardan (`RD_estrellas_N`, la mejor marca): dependen de tiempo y barra de la
  misma partida y el mejor tiempo solo ya no basta para recalcularlas. `Borrar` las limpia.
- `PantallaHistoria`: cada estrella es un logro con su nombre debajo y se rellena la del
  logro conseguido, no "las N primeras", para que se vea si faltó correr o aguantar.
  Estrellas subidas y separadas, línea del tiempo bajada (antes pisaba SIGUIENTE).
- `CalibrarEstrellas`: RÁPIDO = mitad más rápida del jugador bueno + 0.3 s; AGUANTE =
  barra mediana del jugador bueno − 2 puntos. Reparto resultante (bueno / medio, % de
  victorias con 1/2/3★): niveles 1-2 todo 3★ (tutorial: no hay nada más que hacer);
  3-5 entre 74-84 % y 43-65 % de 3★; 6-15 unos 30 % y 15 % de 3★, con 1★ y 2★ presentes.

## 2026-11-05 — Sonido y pantalla de opciones

- **`Sonido.cs`** (objeto `Sonido` en la raíz de la escena): un `AudioClip` por efecto
  (salto, agacharse, choque, Pepto, taco, charco, piso mojado, victoria, se la hizo,
  tripa, botón) y dos músicas. Sobrevive a las recargas (la copia que trae cada recarga
  se destruye sola) para que la música no se corte; cambia de menú a partida según
  `NivelElegido`. Hueco vacío = silencio, así que hoy el juego sigue mudo y funcionando.
  El salto varía ±6 % el tono para no sonar repetido. La tripa suena al CRUZAR el 25 %
  hacia abajo, no en cada frame. Enganchado en PlayerController, SpeedZone, GameManager,
  PantallaHistoria y en `UICartoon.Boton` (todos los botones hechos en código).
- **`Opciones.cs`** (objeto `Opciones` en el Canvas, botón OPCIONES entre el emblema y el
  dino): barras de volumen de música y efectos (guardadas en `RD_vol_musica` /
  `RD_vol_efectos`; la de efectos pita al moverla para oír el volumen) y BORRAR PROGRESO,
  que pide un segundo toque en 3 s y recarga el menú.
- Probado en Play con un pitido generado en memoria (no guardado): suena al pulsar un
  botón, la barra cambia el volumen guardado, el primer toque de borrar solo pide
  confirmación, y tras recargar sigue habiendo un único `Sonido`. Corregida el asa de
  la barra, que al 100 % sobresalía.
- **Estrellas: no se tocó.** Mirado de cerca, no es un ajuste: en los niveles 1-2 no hay
  zonas que cambien el reloj y todos tardan lo mismo, así que por tiempo no hay forma de
  repartir 3 estrellas. Queda como decisión del usuario (TAREAS).

## 2026-11-05 — 17 tramos nuevos, zonas que aceleran, modo infinito, animación del dino

Cuatro tareas pedidas en bloque, por orden.

**Fallo encontrado antes de empezar: lo que acelera rompía el espaciado (D15).** El piso
mojado acelera el mundo x1.4 durante 2 s y el taco x1.35 durante 2.5 s, pero el validador
medía todo a 11 m/s. En «Mojado y dos» los dos bloques llegaban a **0.57 s** uno del otro,
con un salto de 0.75 s. Arreglado en tres sitios:
- `ValidadorPatrones`: tras una zona que acelera, los pares que llegan mientras dura el
  efecto se miden a la velocidad acelerada. Y ahora cada obstáculo se compara con el
  último que pedía ACCIÓN, no con su vecino: un recogible en medio ("bloque, taco,
  triplay") tapaba el par bloque→triplay y nunca se comprobaba. Prueba negativa hecha.
- `ObstacleSpawner` (y su espejo en `SimuladorAguante`): si el tramo trae algo que
  acelera, el respiro hasta el siguiente se alarga por ese factor.
- `SpeedZone` expone `Factor` y `Duracion`. «Mojado y dos»: segundo bloque a 19.3 m.

**Tramos: 16 → 33.** Diecisiete nuevos (Patron_17-33), todos validados. Pensados para
el hueco que había: del nivel 6 en adelante el arranque solo tenía 2 tramos posibles
(los únicos d2+ sin puerta de distancia); ahora tiene 4 en d2 y 7 contando d3. Hay
básicos de d2 a d5 (techo doble, pasillo de techos, zigzag, cuatro saltos, sin respiro),
combinaciones con charco/mojado/tacos, y tres más con Pepto en sitio arriesgado (bajo el
triplay, bajo el andamio, entre bolas) para que el rescate tenga variedad en los niveles
duros. «Sin respiro» lleva +0.5 m sobre los mínimos del validador: no se jugó a mano.
Niveles con rango propio: 10 → d3-4, 13 → d3-5, 14 → d4-5 (el último, sin fáciles).
Recalibrados aguante (todos dentro de objetivo) y estrellas.

**Piso mojado: no sale de menos.** 20 partidas reales del nivel 11 (spawner real, jugador
sin colisión, barra congelada, x5) frente a 2000 simuladas: piso mojado 1.90 real / 1.46
simulado por partida; total 62.7 / 61.6. El "1 de 6" de antes era azar con 3 partidas.
Trampa al medir: el objeto de diagnóstico quedó GUARDADO en la escena al guardar por otra
cosa, y cada recarga creaba otro que recargaba de nuevo (bucle a 2 fps). Apuntado en la
skill `unity-mcp`.

**Modo infinito (D16).** `Nivel_Infinito.asset` (`NivelData.infinito = true`), botón verde
INFINITO en el menú, siempre abierto, con el récord debajo. Sin baño; HUD en metros;
chocar = fin con "Recorriste N m" y récord (`Progreso.MejorDistancia`, clave
`RD_infinito_mejor`). La dificultad sube con la distancia: en 1500 m el rango de tramos
va de d1-2 a d4-5 y el respiro de 1.3-2.1 s a 0.85-1.3 s (`ObstacleSpawner.Rampa`).
Probado en Play: barra oculta, multiplicador 0, contador, final y récord.

**Animación del dino** (`DinoSprite`, solo el dibujo: la caja de choque no cambia).
Estira al despegar (0.86×1.14), aplasta al caer (1.15×0.85) y un poco al agacharse,
todo apagándose en 0.18 s; se inclina con la velocidad vertical (±9°); la carrera va más
rápido cuanto más rápido va el mundo. Medido fotograma a fotograma en Play: pies siempre
en el suelo y sin rebotes falsos por el parpadeo del contacto con el suelo.

## 2026-11-05 — Intro de cómic antes del nivel 1

El usuario dio la trama de arranque (lonche de tacos en una viga → la panza ruge → baja
de prisa → pregunta por un baño → "allá, al otro lado de la obra") y generó las 6 viñetas
(`Assets/Art/Historia/Intro_01..06`).

- **`Intro.cs`** (objeto `Intro` en el Canvas, último hijo): arma su interfaz en código con
  UICartoon (cartel crema para el texto, botón SALTAR amarillo, pista "Toca para seguir").
  Toda la pantalla es un `Button` para avanzar, así el toque en SALTAR no cuenta doble.
  Fundido de entrada, acercamiento lento (6 %) y cartel con rebote. Avanza sola a los 5 s
  salvo la última, que espera el toque: es el arranque del nivel. Tiempo no escalado
  porque se ve con el menú en pausa.
- **Cuándo sale**: `SelectorNiveles.Jugar` la pone delante del nivel 1 si
  `Progreso.IntroVista` es falso (clave `RD_intro_vista`; saltarla cuenta como vista;
  `Progreso.Borrar` la limpia). Botón **HISTORIA** naranja arriba a la derecha del menú
  para volver a verla; desde ahí, al acabar se vuelve al menú.
- Probado en Play: nivel 1 → intro → SALTAR → arranca el nivel 1 corriendo; de vuelta al
  menú el nivel 1 entra directo; HISTORIA abre y SALTAR cierra sin salir del menú.
  Consola limpia. La clave se dejó sin marcar para que el usuario la vea como nuevo.

## 2026-11-05 — Las 14 ilustraciones de historia

El usuario generó las 14 escenas que faltaban (todas con el dino actuando el remate). Van en
`Assets/Art/Historia/Historia_NN_Nombre.jpg` (1376×768) y cada una está asignada a
`imagenHistoria` de su `NivelData`; el nivel 4 sigue con `Historia_Fila`. Importadas como
Sprite con filtrado **bilineal** y sin mipmaps: se muestran reducidas en un marco de 928×528
y con filtrado puntual se verían dentadas. El marco tiene `preserveAspect` y casi la misma
proporción (1.76 vs 1.79), así que no se deforman. Los textos de los carteles (NO FUNSIONA,
SOLO INGENIERO) salieron bien escritos en las imágenes; no hizo falta superponerlos.

## 2026-11-05 — Arte de viga, andamio, charco y piso mojado (y el andamio ya no se salta)

El usuario generó con Google Flow los 4 obstáculos que seguían con cuadrados de color y un
tramo de cable que se repite en vertical. Recortados del magenta con el mismo proceso que el
emblema (filtrado bilineal + transparentes rellenos del marrón del contorno) y escalados para
que el dibujo mida lo que mide su zona de choque.

- **Las zonas que matan no se tocaron**: el dibujo va en un hijo `Vista` aparte. Comprobado:
  viga y andamio siguen matando desde 0.56 sobre el suelo, y el dino agachado (0.44) pasa.
- **Viga**: dibujo con gancho y cadenas; el cable sale de lo alto del gancho.
- **Andamio**: es un andamio COLGANTE (no tiene patas; por debajo se pasa agachado). Se le
  pusieron **dos cables de suspensión** con colisión. Corrigen un fallo que nadie había visto:
  la plataforma mide 4.5 m y a toda velocidad el salto cubre ~6 m, así que **el andamio se
  podía saltar por encima** (como la viga sin su cable).
- **Charco y piso mojado**: un poco hundidos en la línea del suelo para que no floten.
- **Orden de dibujo**: suelo 0 < charcos 1 < viga/andamio/cables 2 < dino 5. Los charcos
  estaban en −1 y el suelo los tapaba al hundirlos.

**Trampa nueva**: al poner un `SpriteRenderer` en modo `Tiled` sobre un objeto que tenía
escala, Unity convirtió el tamaño en escala y el cable de la viga quedó con escala
(0.09, 2.56): mataba hasta 27.9 sobre el suelo y se dibujaba de 0.008 de ancho. Hay que
fijar `localScale = 1` DESPUÉS de configurar el modo y el tamaño. Apuntada en la skill
`unity-mcp`. Validador de tramos: sin cambios.

## 2026-11-05 — Viga suelta en la escena, seguro antes de Play, y estrellas recalibradas

**"Al iniciar me muero por el cable, pero solo hay cable".** Había una instancia del prefab
`Viga` colocada a mano en la raíz de la escena, en (0, −0.27), con `HangingBeam` y solo el
hijo `Cable`: es el resto del incidente del 2026-11-03 (se borró la pieza de la viga pero no
su raíz). Mientras el cable estuvo apagado en el prefab era invisible; al encenderlo, al dar
Play se movía hacia el dino y lo mataba **en todos los niveles**. Borrada. Comprobado en el
nivel 7: 0 cables en escena al arrancar (el dino murió contra un montículo, sin nadie jugando).

**Seguro** (`Assets/Editor/RevisionEscena.cs`): al pulsar Play revisa la escena y, si hay un
obstáculo colocado a mano y activo, **cancela el Play** y lo selecciona. Los inactivos los
avisa igual, porque pueden encenderse con un cambio de prefab, que es justo lo que pasó.
Menú *RunnerDino > Revisar escena*. Probado colocando una viga a propósito: canceló el Play.

**Estrellas: 3 eran imposibles en los 15 niveles, y 2 en los niveles 1-5.** El listón se
calculaba sobre `TiempoNeutro` (hasta la META), pero el reloj sigue hasta TOCAR EL BAÑO
(~1.3 s más). Y sin piso mojado no hay forma de recuperar ese tiempo, así que en los niveles
1-5 todo el mundo sacaba 1 estrella. Ahora `SimuladorAguante.CalibrarEstrellas` (menú
*RunnerDino > Calibrar estrellas*) fija los listones con los tiempos que salen en CADA nivel:
3★ = el cuarto más rápido del jugador bueno, 2★ = la mitad más rápida del medio, +0.3 s de
tolerancia. En los niveles 1-2 no hay zonas, todas las llegadas tardan igual, y llegar ya
da las 3. Reloj del simulador contrastado con el juego: 2.80 s simulado frente a 2.7 s real.
El simulador ahora mide el baño de borde a borde (antes, de centro a centro).

## 2026-11-05 — Cable de la viga devuelto, y corrección de un error mío

El usuario probó el nivel 7 (bien) y notó que al caer la viga no se ve el cable. El cable
estaba apagado desde el 2026-11-03, cuando pidió ocultarlo mientras la viga no tuviera arte.

**Corrección:** al apagarlo dije que su collider era redundante "porque queda dentro de los
2 m de la viga". Era falso. La viga ocupa de 0.56 a 0.86 sobre el suelo y el salto sube el
pie hasta 2.06: **sin cable, la viga se podía saltar por encima** en vez de agacharse. El
cable (de 0.86 a 10.86, tag `Obstacle`) es lo que obliga a agacharse. Medido con la
geometría real antes de encenderlo. Vuelve a estar activo con su colisión; el validador
sigue pasando.

## 2026-11-05 — Paso 7: aguante calibrado con simulador, y rescate de Pepto

**Multiplicador por nivel** (`NivelData.aguanteMultiplicador`, D4): la bajada base
(`Aguante.bajadaPorSegundo`, 1.4/s) sigue siendo una sola y cada nivel la multiplica. Lo
pone el spawner al aplicar el nivel (`Aguante.Multiplicador`).

**Simulador** (`Assets/Editor/SimuladorAguante.cs`, menú *RunnerDino > Calibrar aguante*).
Reproduce la lógica del spawner y juega cientos de partidas por nivel con tres perfiles:
*bueno* (esquiva todos los tacos, coge todos los Peptos), *medio* (esquiva 60%, coge 70%)
y *bot* (pisa todo, como el arnés). 22.500 partidas en 1.6 s. Se eligió frente al bot porque
lo que decide la barra es la VARIANZA (D8), y medir una varianza pide cientos de partidas.

**Lo que destapó: la barra era una lotería.** Con el generador tal cual, en los niveles 7-15
el jugador medio llegaba con la barra a ~55 (le sobraba), pero un 6-14% de partidas se perdía
igual, y **el jugador perfecto perdía un 1%**: puro azar, cuando tocaban pocos tramos con Pepto.
Bajar la bajada no lo arregla (o se pierde por suerte, o la barra deja de importar).

**Rescate de Pepto** (D14): con la barra por debajo de `umbralRescate`, el spawner elige
entre los tramos que traen Pepto. Barrido del umbral con el simulador:
- 0.35: demasiado fuerte, la barra se queda en la mitad y no importa.
- 0.10: aún hay lotería al final (perfecto pierde 1% en 14-15).
- **0.15: elegido.** Medio llega con ~1/3 de barra y pierde del 2% (nivel 5) al 15% (nivel
  15); perfecto pierde 0% en todos.
- 0.20: demasiado blando.

**Multiplicadores escritos**: 1.10 · 1.03 · 0.96 · 1.02 · 1.39 · 1.51 · 1.73 · 1.79 · 1.78 ·
1.79 · 1.70 · 1.90 · 1.80 · 1.79 · 1.77 (niveles 1 a 15). Los niveles 1-4 no tienen tacos
ni Pepto: ahí manda que la barra llegue holgada (45 → 38).

**Contraste con el juego real**: 3 partidas reales del nivel 11 (sin barra y con el jugador
apartado) contando lo que genera el spawner, frente a 1.000 simuladas. **Total de piezas:
54.0 real, 53.9 simulado.** Las frecuentes casan (Bloque 23.7/24.1, Pepto 3.0/3.3, Viga
3.3/3.4). Las raras bailan más con solo 3 partidas; el piso mojado salió 1 vez frente a ~6
esperadas (p ≈ 1%), apuntado para revisar.

Notas de método:
- `RuntimeInitializeOnLoadMethod(AfterSceneLoad)` salta solo al arrancar el juego, NO en
  cada `SceneManager.LoadScene`. El contador de prueba no se enganchó en la primera partida.
- La bisección del multiplicador da desvíos de 1-3 puntos sobre el objetivo de fallo: con el
  rescate el resultado no es del todo monótono en el multiplicador, y 400 partidas tienen
  ±1.5% de ruido.

## 2026-11-04 — Título real, 15 niveles, pantalla de historia, validador y pulido

**Título del juego: "Dino Runner to the Bathroom".** El menú decía "DINO PEPTO", que es
el nombre del **frasco recogible**, no del juego: error mío al montar el menú. Corregido.
El resto de menciones de "Dino Pepto" en código y docs se refieren al frasco y están bien.

**Validador de espaciado permanente** (`Assets/Editor/ValidadorPatrones.cs`, menú
*RunnerDino > Validar tramos*). Calcula el vuelo del salto **de la física del jugador**
(jumpForce / gravityScale), no lo tiene escrito: si cambia el salto, la regla cambia sola.
Revisa todos los `PatronData` del proyecto y el respiro de cada nivel. Prueba negativa
hecha: con "Dos bloques" a 0.64 s lo detecta y dice "mover Bloque 1.8 m a la derecha".

**El ritmo pasa a ser del nivel.** Los campos `intervaloMin/Max`, `probGrupo` y
`separacionGrupo` de `NivelData` eran **código muerto** desde que entraron los tramos:
el ritmo lo marcaba un respiro global que ningún nivel tocaba, así que la palanca de
dificultad más fuerte (D5) no estaba al alcance de los niveles. Ahora cada nivel tiene
`respiroMin/Max`. Borrados también `multiSpawnChance/GapX` y la lista `eligible` del
spawner. `Editor/RunnerSetup.cs` (el montaje inicial) escribía dos de esos campos; quitadas
esas dos líneas, pero **no se borró el archivo** (ver TAREAS).

**Paso 6: los 15 niveles** (`Assets/Niveles/Nivel_01..15`). Cada nivel presenta UNA cosa
nueva (roster acumulativo), de 300 m a 900 m, respiro de 1.30 a 0.85 s, `dificultadMin`
nunca por encima de 2 (con 3 no hay tramos sin puerta de distancia y la pista empezaría
vacía). Comprobado por código: ningún nivel empieza vacío y todo obstáculo que un nivel
presenta sale en algún tramo suyo.
- **Tramo 16 "Pepto de premio"** nuevo: el taco (trampa) y el Pepto (rescate) llegan
  juntos en el nivel 5. Antes el Pepto solo salía en un tramo que exigía la viga (nivel 7).

**Paso 4: pantalla de historia** (`PantallaHistoria.cs`). Sale al **ganar**, sustituyendo
al cartel de victoria (dos pantallas seguidas serían un toque de más entre niveles): título
del nivel, ilustración en marco crema, remate, estrellas, tiempo, y botones Otra vez /
Niveles / Siguiente. En el nivel 15 "Siguiente" pasa a "AL MENÚ". Sin ilustración usa el
dino de apuro. Los 15 remates salen del borrador `HISTORIA.md`; el nivel 4 ya lleva la
imagen `Historia_Fila`. Probado ganando de verdad una copia en memoria del nivel 4 con la
meta a 5 m: sale la pantalla, se guarda el récord, se abre el nivel 5, y "Siguiente" carga
el nivel 5 con su meta de 450 m.

**Pulido de la evaluación**: HUD con Lilita One y contorno; cartel opaco (`PanelFinal`)
detrás del texto de final de partida, que antes flotaba sobre el fondo.

Nota de método: en este entorno, un heredoc de Python lanzado desde Bash convierte `\n`
en un salto de línea real dentro de los strings de C#. Para tocar strings con `
` en
código C#, usar la herramienta de edición, no Python.

## 2026-11-04 — Emblema, dino de apuro y animación del menú por código

El usuario generó con Google Flow el **emblema** (insignia con el dino, el Pepto y el
baño) y el **dino en pose de apuro** señalando. El mini clip no lo pudo hacer, así que
**la animación se hizo por código** (`AnimacionMenu.cs` + `GotaSudor.cs`) en vez de con
vídeo: un vídeo generado hace "temblar" el pixel art (cada fotograma redibuja los
píxeles), pesa en el móvil y no se puede retocar.

- **Dino (modo Apuro)**: saltitos en el sitio con `|sen|`, aplastar/estirar al caer con
  el pivote en los pies (se aplasta contra el suelo, no hacia el centro), balanceo de un
  pie a otro y gotas de sudor que saltan de la cabeza, caen con gravedad y se desvanecen.
- **Emblema (modo Latido)**: respira, escala ±3.5% y gira ±2°.
- Ambos usan **tiempo no escalado**: el menú congela el mundo con `timeScale = 0`, y con el
  tiempo normal la animación se quedaría quieta justo en la única pantalla donde se ve.
  Comprobado en ejecución con `timeScale = 0`: el dino en mitad de un salto, aplastado
  1.035×0.965, y dos gotas en el aire.

**Composición nueva**: columna izquierda con el emblema arriba y el dino abajo, apoyado en
la cinta y **señalando hacia la rejilla**; título y rejilla desplazados a la derecha
(carteles de 230 a 210 px para que quepan las tres filas sin tocar la cinta).

**Recorte de las dos imágenes**, con dos detalles nuevos respecto al proceso de siempre:
1. Halo de JPG: se quitan los píxeles del borde que siguen siendo claramente magenta
   (rojo y azul > verde + 60), en 3 pasadas. La botella rosa sobrevive (comprobado con un
   punto de control).
2. **Los píxeles transparentes se rellenan del marrón del contorno**, no se dejan en
   magenta. Estas imágenes usan filtrado bilineal + mipmaps (son de 2752 px, no pixel art
   de rejilla real, y con `Point` se verían dentadas al reducirlas), y el filtrado mezcla
   el color de los píxeles transparentes con sus vecinos: con magenta habría salido un
   halo rosa en todo el contorno.

El sprite viejo del dino de la cabecera (`CorrerB_0`) se quitó del menú.

## 2026-11-04 — Tipografía Lilita One y evaluación del juego

**Tipografía.** El menú y la pantalla de final pasan de `LiberationSans SDF` (la sans fina
que trae TextMesh Pro) a **Lilita One**, descargada de Google Fonts con su licencia OFL
(`Assets/Fonts/OFL-LilitaOne.txt`; permite uso comercial y empaquetarla en el juego).
Font asset dinámico + un material de contorno **compartido** como asset
(`LilitaOne Contorno.mat`), en vez de instancias de material por texto que no se guardan.
Verificados por código todos los caracteres del español (á é í ó ú ü ñ ¡ ¿).
Aplicada a: título del menú, números y récord de los carteles, botones "Otra vez" y
"Niveles", y cartel de final. **El HUD de partida sigue con la fuente vieja**: no entraba
en el pedido y queda como tarea.

Nota de método: `AssetDatabase.DeleteAsset` dentro de `Unity_RunCommand` hace fallar el
comando entero con "User interactions are not supported", **aunque no llegue a
ejecutarse**. El MCP lo rechaza al analizar el código, no al correrlo.

**Evaluación con capturas de partida** — lo que se ve mal y no se había visto:
1. El cartel de final (*¡GAME OVER!*) va sin panel detrás, sobre el fondo cargado, y el dino
   muerto queda encima de la primera letra.
2. El HUD (distancia, tiempo) es texto blanco fino sobre cielo claro: poco contraste.
3. El dino es pequeño: ~9% del alto de pantalla. En un teléfono es una figura de 1 cm.
4. El espejado del parallax se nota: con dos grúas iguales a cada lado del centro, la
   simetría salta a la vista.

## 2026-11-04 — Plugins: `claude-security` instalado, el resto pendiente de decidir

Nuevo `.claude/settings.json` (ámbito proyecto, para commitear) con el marketplace
oficial declarado y **`claude-security`** habilitado: escaneo de vulnerabilidades bajo
demanda, con cada hallazgo cuestionado antes de reportarse. Elegido sobre
`security-guidance` porque ese otro engancha hooks en cada edición, y en código de
gameplay en C# eso es ruido constante.

`.claude/settings.local.json` queda intacto (sus 4 permisos siguen ahí): el nuevo archivo
es el compartible, el local sigue siendo el personal.

**Playwright se instaló y se quitó el mismo día**, a petición del usuario tras señalarle
que es automatización de navegador y el proyecto no tiene nada web.

De los seis pedidos, **cuatro no existen en el directorio oficial** (3585 entradas
buscadas por nombre y por descripción). Ponytail ya estaba como skills del proyecto. Los
otros tres viven en repos de terceros donde **varios repos distintos comparten el mismo
nombre**, así que no se instaló ninguno a ciegas: instalar un plugin ejecuta su código.
Detalle y candidatos en `TAREAS.md`.

## 2026-11-04 — Rediseño del menú y skill `interfaz-cartoon`

El menú de la primera versión era un panel gris con botones planos: funcionaba pero no
pegaba con un juego cuyo arte es un dinosaurio albañil. Rehecho como **cartelería de
obra**: cinta de peligro arriba y abajo, carteles redondeados con contorno marrón grueso
y labio inferior, el arte de la obra de fondo y el dino apoyado junto al título.

**Lo que hace que lea cartoon**, por orden de impacto: contorno oscuro y gordo en todo >
volumen por bandas planas (nunca degradados) > esquinas redondas generosas > carteles
ligeramente rotados ±2° alternando, para que no parezcan celdas de una tabla.

Los sprites de interfaz **se generan por código** (`Assets/Art/UI/`): rectángulo
redondeado, su versión solo-contorno, estrella llena, estrella hueca y candado. No hacía
falta pedir arte para esto, y generarlos garantiza que el grosor del contorno sea idéntico
en todas las piezas. Van con `border` puesto para 9-slice y `FilterMode.Point`, porque el
resto del juego es pixel art y el filtrado bilineal deja el contorno difuso.

**Tres fallos que solo se vieron mirando la pantalla, no compilando:**

1. *Las estrellas y el candado salían como cajas vacías.* La fuente del proyecto
   (LiberationSans SDF) no trae los glifos ★ ☆ 🔒. Ahora son sprites dibujados.
2. *El fondo dejaba ver el juego por detrás.* Usé `Fondo_Obra_Cercano` como panel, pero
   esa imagen tiene el cielo transparente de cuando se recortó con chroma key. Hizo falta
   una base opaca debajo.
3. *El contorno de 8 px no se distinguía* sobre el amarillo. Subido a 14.

Nota de método: la UI en `ScreenSpaceOverlay` **no la renderiza ninguna cámara**, así que
`Unity_Camera_Capture` devuelve la escena sin interfaz y `ScreenCapture.CaptureScreenshot`
está bloqueado por el MCP. Para verla hay que pasar el Canvas a `ScreenSpaceCamera` en
play y renderizar la cámara a una `RenderTexture` a mano. Es un cambio de play mode, así
que no toca la escena en disco. Dos artefactos de ese truco que parecen bugs y no lo son:
el jugador se cuela por delante del canvas, y `Destroy` (diferido) deja tarjetas viejas
vivas si capturas en el mismo frame — hay que usar `DestroyImmediate`.

**Skill nueva del proyecto: `.claude/skills/interfaz-cartoon/`**, con la paleta, las
reglas de forma, los tamaños mínimos para móvil, las trampas del MCP al crear UI y la
receta de los sprites 9-slice en `references/sprites-9slice.md`. El código vive en
`UICartoon.cs`, que usan tanto el selector en ejecución como los comandos del editor, para
que el estilo no se desincronice entre pantallas.

También `SelectorNiveles.Refrescar()` es público ahora, para rehacer la rejilla cuando
cambia el progreso sin recargar la escena, y la rejilla se adapta: con 5 niveles o menos
se centran, porque un cartel suelto en una cuadrícula de 15 huecos parece un fallo.

## 2026-11-04 — Pasos 3 y 5: progreso por nivel y menú

**Paso 3 — progreso por nivel.** `Progreso.cs` centraliza lo único que el juego recuerda
entre partidas: hasta qué nivel llegó el jugador y su mejor tiempo en cada uno. Antes
había **una sola clave global** (`MejorTiempo`) que cualquier nivel sobreescribía.
No guarda las estrellas: salen del mejor tiempo y del `NivelData`, así que guardarlas
sería un segundo dato que se puede desincronizar del primero.

**Las estrellas midieron mal al primer intento, y se vio comparándolas con el bot.**
Calculé un "tiempo ideal" simulando la curva de velocidad sin zonas (42.30 s para el
Nivel_01) y puse los márgenes POR ENCIMA (×1.04 y ×1.12), dando por hecho que era un
suelo. No lo es: el bot había ganado en **39.6 s**, por debajo de mi supuesto mínimo,
porque el piso mojado acelera el mundo. Con esos márgenes **toda victoria daba 3
estrellas** y las estrellas eran decorado.

Invertido: la referencia es la carrera **neutra** (`NivelData.TiempoNeutro`) y los
márgenes van por debajo de 1 — 3 estrellas con ×0.95, 2 con ×1.00, 1 por llegar. Así las
estrellas premian lo único que el jugador puede hacer con el reloj: usar el piso mojado y
esquivar la arena. Comprobado contra los tiempos que el bot consiguió de verdad:
39.6 s → 3★ · 41.4 s → 2★ · 42.9 s → 1★. Spread real, no todo 3.

Calcular el tiempo neutro en vez de ponerlo a mano evita ajustar dos números en cada uno
de los 15 niveles: basta el margen, que es relativo.

**Paso 5 — menú y selector.** `SelectorNiveles` es un panel en la MISMA escena, no una
escena aparte: una segunda escena duplicaría cámara y canvas, que es justo lo que evitaba
D1. El ciclo es menú → (elige) **recarga la escena** → juega → resultado → menú.

Recargar en vez de reconfigurar el spawner en caliente es lo que hace que esto sea
simple: el spawner lee el nivel en su propio `Start` (`NivelElegido.Actual` manda sobre el
inspector) y no hay ningún orden de arranque que cuadrar. `NivelElegido` puede ser un
static porque los `NivelData` son assets, no objetos de escena, y sobreviven la recarga.

El final de partida pasa de "toca para reiniciar" a dos botones, **Otra vez** y
**Niveles**. El toque global queda solo como salida si la escena no tiene los botones
puestos: con botones en pantalla, tocar en cualquier parte reiniciaría a la vez que el
botón.

La rejilla es 5×3, justo para los 15. El botón muestra número, estrellas (★ conseguidas y
☆ pendientes, para que se vea lo que falta) y récord. Los bloqueados salen en gris y no
son pulsables.

Probado el ciclo entero en ejecución: menú con el mundo congelado (`timeScale 0`,
0 obstáculos) → pulsar nivel 1 → recarga y el spawner coge `Nivel_01` → se juega → muere →
aparecen los dos botones → "Niveles" vuelve al menú con la selección olvidada.

## 2026-11-03 — La bola adelantaba al triplay, y fuera el cable

**El usuario se topó con el triplay y la bola de cemento encima.** Causa medida en el
tramo "Cierre duro": el triplay llegaba a **2.18 s** y la bola a **2.06 s**. La bola va
10 m MÁS ATRÁS en el patrón y llegaba ANTES, porque rueda a 1.5× y adelanta a lo que
tiene delante.

El error de fondo: `offsetX` se interpretaba como **posición**, y para la bola posición y
llegada no son lo mismo. Ahora el spawner coloca cada entrada por **tiempo de llegada**:

    x = jugadorX + factor * (spawnPositionX + offsetX - jugadorX)

Así la bola recorre 1.5 veces la distancia y tarda lo mismo en llegar que si fuera normal.
Medido en marcha con el tramo soltado a mano: **Zanja 0.00 s → Triplay 1.66 s →
Bola 3.20 s**, con la bola cerrando a 9.9 m/s (1.5 × 6.6). El orden es el que dice el
patrón.

Efecto secundario bueno: ahora `offsetX` significa *metros de llegada* para todo, así que
el validador ya no tiene que compensar la bola con una velocidad distinta. Revalidados los
15 tramos en espacio de llegada: **0 con holgura corta**, y con más margen que antes
(triplay → bola pasa de 0.61 s a 0.91 s).

El cálculo del largo del tramo (para no encimar el siguiente) también pasa a espacio de
llegada: el ancho de lo que va rápido cuenta **dividido** por su factor, porque ocupa
menos tiempo.

**El cable de la viga, apagado.** El usuario pidió que si la viga no va a salir bien,
tampoco salga el cable. Era un hijo de 10 unidades de alto, color (0.2, 0.2, 0.2) y
—lo importante— **con tag `Obstacle`**. Apagado el GameObject entero, no solo el
SpriteRenderer: dejar el collider con el dibujo oculto habría sido un peligro invisible.
No se pierde nada de jugabilidad: el cable mide 0.06 de ancho y queda dentro de los 2 m
de la viga, así que su collider era redundante. La viga sigue con 1 collider de 2.00 m,
borde bajo a 0.56 sobre el suelo.

## 2026-11-03 — La viga que no salía, el destello azul y fuera los peones

**La viga no aparecía nunca.** No era el prefab (está intacto: `HangingBeam` +
`Rigidbody2D` en la raíz, collider y sprite en los hijos `Viga` y `Cable`). Era el
filtro: `Nivel_01` tenía `dificultadMin/Max` **1-3** y los dos tramos con viga son
**d4**. Con ese rango quedaban fuera **5 de los 15 tramos** (viga, andamio, bola).
Nivel_01 pasa a **1-5**. La curva de dificultad dentro de la carrera ya la dan las
distancias mínimas de cada obstáculo (viga 100 m, andamio 150, bola 250), así que
abrir el rango no mete obstáculos duros en los primeros metros.
Pendiente de verdad: la viga sigue con el sprite `Square` de placeholder. Su arte es
uno de los cuatro que faltan.

**El destello azul al terminar el fondo.** `Parallax` creaba siempre **dos** copias.
Las capas miden 14.33 de ancho y la cámara ve 20.00: en el instante en que una copia
salta al final, la otra solo cubre un ancho de imagen desde el borde izquierdo y
quedaban **5.67 unidades** al descubierto, que es el color de fondo de la cámara.
Ahora calcula las copias que hacen falta — la tira tiene que medir lo que ve la cámara
MÁS un ancho de imagen, que es lo que ocupa la pieza que viaja — y las reparte
espejadas de forma alterna, con número par para que el espejado siga encajando al dar
la vuelta. Medido: 4 piezas, tira [-13.57 .. 43.77], **hueco entre piezas 0.000**,
cubre la cámara [-10 .. 10].
Esto dependía del aspect ratio, así que en un móvil más ancho habría salido igual o peor
con cualquier número fijo de copias.

**Peones de fondo fuera**, a petición del usuario. `CapaPeones` borrada de la escena.
Queda una sola capa con `Parallax` (`FondoCiudad`). Los sprites de peones siguen en
`Assets/Art/Sprites` por si se recuperan.

Nota de método: mi primer comando de prueba buscó el collider de la viga en la **raíz**
del prefab y dio "no hay Collider2D", que parecía el bug. Está en los hijos. Leer la
jerarquía antes de concluir.

## 2026-11-03 — Patrones: el juego pasa de 142 a 346 m de media

El generador aleatorio producía combinaciones imposibles (D7: el bot ganaba 1 de 3).
Ahora el spawner suelta **tramos** diseñados (`PatronData`) en vez de obstáculos sueltos.
Pero lo que de verdad arregló el juego no fueron los tramos: fueron **tres errores de
espaciado** que solo se vieron midiendo.

**1. `PatronData.Largo` ignoraba el ancho del último obstáculo.** `Largo` es el mayor
`offsetX`, no el borde derecho. Un `AndamioBajo` de 4.5 m al final de un tramo dejaba
que el tramo siguiente cayera encima. Ahora el spawner mide el borde derecho **real**
de lo que acaba de instanciar (`Collider2D.bounds.max.x`, con `Physics2D.SyncTransforms()`
antes, o devuelve la posición vieja de física).
Efecto medido: distancia media 142 → 222 m.

**2. El respiro se trazaba con la velocidad del momento, y el mundo acelera.** El hueco
se pide en segundos pero se materializa en metros; si se traza a 6 m/s y el jugador llega
a 11 m/s, el hueco dura 6/11 de lo pedido. Ahora se traza con `maxSpeed`.

**3. El mínimo entre dos obstáculos no es el tiempo de reacción: es el vuelo del salto.**
Esto era el error de fondo. El validador exigía 0.45 s entre dos obstáculos de salto, pero
`jumpForce 11` con `gravityScale 3` da **0.748 s de vuelo** (apice 0.374 s, altura 2.056 u).
Dos bloques a 0.64 s de distancia son imposibles: el dino **aterriza encima del segundo**.
La autopsia lo dijo igual las cinco veces: `mato: Bloque (saltar) ... suelo=False`, a media
altura. Reespaciados 4 de los 15 tramos, y `respiroMin` subido de 0.6 a 0.85 s porque el
empalme entre tramos tenía el mismo problema.
Efecto medido: 0 de 5 → **1 victoria de 5 más otra que llegó a 400/400 y chocó en la meta**,
distancia media **346 m**.

**Dos fallos del arnés que parecían bugs del juego**, apuntados porque volverán a pasar:

- *El bot se levantaba estando ya debajo del triplay.* Decidía agacharse mirando el
  obstáculo "siguiente", y en cuanto el dino entra 0.3 m en el triplay éste deja de ser
  el siguiente. Hay que preguntar "¿estoy bajo un techo?" (solape real), no "¿qué viene?".
- *La cordura medía el salto en 40 frames* y daba 0.92 u en vez de 1.95, más un 0.000 por
  saltar en el aire. La ventana tiene que ser por **tiempo** y hay que esperar a estar en
  el suelo. Sin la cordura arreglada habría creído cinco muertes falsas.

Estado: 15 tramos, 0 con holgura corta. Escena guardada, arnés borrado,
`ObstaclesContainer` con 0 hijos y 11 tipos.

## 2026-11-03 — Escena restaurada tras un movimiento accidental

El usuario movió cosas en el editor y no supo deshacerlo. Auditoría contra los valores
conocidos, y tres hallazgos:

1. Una instancia suelta de `Viga` en (0, −0.27). Peor: era **el hijo** del prefab, no la
   raíz, así que tenía collider con tag `Obstacle` pero sin `HangingBeam` ni Rigidbody —
   un obstáculo quieto que mata y no se mueve. Borrada.
2. `FondoCiudad` desplazado 0.26 (la escala estaba bien). Devuelto a (0, 2.62, 10).
3. `CapaPeones` borrada entera. Recreada con los mismos valores.

`UIManager` y `GroundScroller` como objetos raíz están vacíos y son del proyecto
original; se dejan.

Tabla de valores de referencia de toda la escena añadida a la skill `unity-mcp`, para
que la próxima vez sea una comparación y no una investigación.

## 2026-11-03 — Agachado, empalme del piso y tres capas

**El dino encogía al agacharse.** Causa: `DinoSprite` calculaba la escala POR ESTADO
contra la altura del collider, y al agacharse la caja mide la mitad, así que el dibujo
encogía en vez de cambiar de pose. Ahora hay **una escala única de personaje**, fijada
una sola vez de pie (0.1360) y usada en todos los estados. El dibujo de agachado ya
viene más bajo de por sí; no hay que encogerlo encima.
Medido: `Dino_Agachado` pasa de verse 0.72 x 0.443 a **1.051 x 0.646** (46% más alto).
Consecuencia a vigilar: el dibujo agachado (0.646) es más alto que su hitbox (0.443),
así que bajo el andamio el lomo rozará visualmente la viga. Se lee como "pasar raspando";
si molesta, subir la viga ~0.1 sin tocar la holgura de la hitbox.

**"Los objetos flotan".** Medido: **no flotaban**. Con `Physics2D.SyncTransforms()` el
desfase dibujo-collider es 0.000 en los nueve tipos (solo la Zanja -0.150, a propósito).
*Trampa de medición:* `Collider2D.bounds` usa la posición física, que no se actualiza al
mover un transform en el editor sin `SyncTransforms()`. Sin eso daba un desfase falso de
0.83 idéntico en todos, que es justo la pinta de un bug real.
Lo que sí pasaba: el fondo trae su propia tierra oscura y mi piso empezaba justo debajo
con una costra mucho más clara y una línea de corte dura. Eso leía como una repisa y
hacía parecer que todo lo de encima estaba levantado. Arreglado muestreando el color
real de la tierra del fondo — **(143,106,84)** — y usándolo como superficie del piso,
sin línea de borde.

**Tres capas de parallax**: ciudad 0.18 · peones 0.40 · suelo 1.0.
La imagen de andamios **no sirve** como capa media: está llena de estructura de arriba
abajo y solo tiene un 5% de cielo recortable, así que taparía la ciudad igual. En su
lugar, capa de peones hecha con `Peones_Sheet`: 3 obreros desaturados y oscurecidos
(×0.70), repartidos en un lienzo ancho y bajo (4096x260) para que salgan chicos y
separados. Primer intento salieron casi 3× el dino; ahora miden 0.72 contra 0.886 del
dino y van detrás de la valla, cumpliendo la regla de legibilidad.

## 2026-11-03 — Bola de cemento, piso y fondo con parallax

**Bola de cemento** dibujada por código (128x128): esfera con luz desde arriba-izquierda,
picaduras de concreto y dos grietas, contorno oscuro de 2 px como el resto.
Bug propio en el camino: para encajarla reescalé la raíz del prefab y **encogí también el
collider** (diámetro 0.547 en vez de 0.700). Se arregla ajustando el **PPU del sprite**
(128 → natural 1.00) en vez de la escala, que es de quien depende la hitbox.

**Piso.** El usuario avisó de que el rectángulo café plano no encajaba con el ambiente.
Dibujado un piso de obra de 2048x358 formado por **8 repeticiones idénticas** de un tramo
de 256 px. Eso permite que `GroundScroller`, en vez de volver a la posición inicial,
**adelante exactamente un tramo (4.966 u)**: visualmente idéntico, sin salto. Con color
plano el salto no se notaba; con textura sí se habría notado.
Primera versión salió demasiado dominante (vetas muy regulares, piedras como lunares);
v2 con degradado a oscuro hacia abajo, vetas solo en la franja alta y grava de bajo
contraste, para que no compita con el fondo.

**El mismo error de escala, otra vez.** Asigné el sprite del piso a la raíz del Ground,
que tiene escala 39.73 x 6.96 pensada para un sprite de 1x1. Como el piso mide 20.48 x
3.58 de natural, acabó midiendo 813 unidades y tapando la pantalla entera. La vista va
en un hijo `Vista` escalado a `(1/natural)`, igual que en los obstáculos y el dino.
**Regla ya aprendida tres veces: si la raíz lleva escala para el collider, el sprite va
en un hijo.**

**Fondo con parallax.** La imagen 41 (la más limpia de las que mandó el usuario) como
capa de ciudad, a 8 u de alto y factor 0.18 de la velocidad del mundo.
`Parallax.cs` (nuevo) crea sola una **segunda copia espejada**: el borde derecho de una
encaja con el de la otra, así que no se ve costura aunque la imagen no sea tileable.
Segundo detalle: las dos copias hay que arrancarlas pegadas al **borde izquierdo de la
cámara**, no centradas en 0, o queda un hueco negro a la izquierda (cubren hacia la
derecha).

## 2026-11-02 — El dino deja de verse apretado

El usuario reportó que el personaje se veía "apretado, delgadito" y que al agacharse
"se hacía pequeñito". Eran dos fallos míos, no del arte:

1. **Deformación.** Al vestir los prefabs puse el sprite a *llenar* la caja de colisión.
   La caja del jugador es 0.500 x 0.886 (proporción 0.564) y el dibujo 618x722 (0.856),
   así que lo estaba comprimiendo **al 66% de su ancho natural**.
2. **Agachado aplastado.** `PlayerController` agacha con `localScale.y *= 0.5` y la vista,
   al ser hija, heredaba el aplastamiento. Mostraba el dino de pie achatado en vez del
   sprite `Dino_Agachado`, que existía sin usar.

`DinoSprite.cs` (nuevo) en el hijo `Vista`: elige el sprite por estado, escala **siempre
uniforme** (nunca estira), divide por la escala del padre para cancelar el aplastamiento,
y ancla el dibujo por los **pies** al fondo del collider. La altura del dibujo sigue a la
del collider, así que el ancho sale solo de la proporción del propio dibujo.
`PlayerController` expone `IsCrouching()` y `OnGround()` para eso.

Decidido (opción a): **el dibujo se ve más ancho que la hitbox** (0.616 contra 0.500 al
correr). Es lo normal en un runner —perdona roces— y no obliga a recalibrar nada.

**Ciclo de correr.** El usuario generó dos tiras nuevas. La 38 no se pudo cortar (los
dinos casi se tocan); la 39 sí, y salió perfecta: 6 cuadros con los pies de los seis en
el mismo `y=521`, gracias a las marcas de línea de piso que traía dibujadas.
Pelea del corte, por si vuelve: los huecos entre cuadros **no** quedan en cero absoluto
por ruido JPEG, así que hay que usar un umbral **relativo** a la columna más llena
(maxN/12), no exigir cero. Y las marcas de piso se quitan mirando desde abajo con un
criterio preciso: **una raya es un solo tramo continuo** que cruza el ancho, mientras que
dos pies son dos tramos. Con un criterio flojo ("fila ancha y poco rellena") se comían
los pies: 34 filas borradas de más en tres cuadros.

Verificado en ejecución: deformación **0.0%** en todos los estados, desfase de pies
**0.000**, y la animación avanza (CorrerB_2 → 4 → 5).
**Sin verificar todavía:** el cambio de sprite al agacharse y al saltar. En la prueba el
agachado nunca llegó a dispararse (la hitbox siguió en 0.886), así que el componente
reportó correctamente el estado que había; lo que falló fue mi inyección de teclas.

## 2026-11-02 — Paso 1 de la campaña: el nivel es un archivo

Entrevista de 7 preguntas contestada; decisiones en `DECISIONS.md` (nuevo).
Rumbo: 15 niveles, roster por nivel, patrones encadenados, historia entre niveles,
estrellas 1-3, desbloqueo lineal, último nivel más largo.

- `NivelData.cs` (ScriptableObject): distancia, curva de velocidad, ritmo y roster.
- `ObstacleSpawner`: campo `nivel` y `AplicarNivel()` en `Start()`. El roster filtra en
  `SpawnObstacles()`. **Roster vacío = todos**, para que el nivel 1 no cambie nada.
  Nuevo campo `speedIncreaseAmount` (antes el +0.2 estaba escrito a mano en el código).
- `Assets/Niveles/Nivel_01.asset` con la calibración actual copiada valor por valor.

Verificado: los 9 valores efectivos tras `AplicarNivel()` son idénticos a los de antes
(400 / 6 / 11 / 1 / 0.2 / 1 / 2.2 / 0.25 / 1.2), y el roster filtra (con roster de 2
prefabs solo salieron esos 2 en 14 s).

**Hallazgo gordo.** Al correr tres partidas para distinguir refactor de varianza, el bot
ganó **1 de 3**: murió a los 382 m (aguante a 0), ganó en 42.9 s, y murió a los 41 m en
5.4 s. El generador aleatorio ya produce partidas imposibles. Detalle en `DECISIONS.md`
(D7), y corrección de lo que dije antes sobre el aguante (D8): no está flojo, está sin
controlar.

## 2026-11-02 — Cuatro obstáculos dibujados por código

Prueba de flujo completo con los 11 tipos y el arte nueva, los tres pasan:

- **FLUJO 1**: GANÓ, 400/400 m en 41.2 s, récord 41.3 guardado.
- **FLUJO 2**: reinicio desde la pantalla final limpio (timeScale 1, barra ~96, récord conservado).
- **FLUJO 3**: muerte por choque con su mensaje propio.

**Dato que importa: el aguante terminó en 56.5 y su mínimo en la partida fue también
56.5.** O sea que la barra nunca estuvo en peligro — bajó recta hasta el final sin
acercarse a cero. Con 1.4/s la mecánica está puesta pero no muerde. Es la segunda
corrida seguida que lo dice (la anterior: final 47.9, mínimo 37.4). Número siguiente a
probar: **1.7/s**. Sigue pendiente de que lo juegue un humano: el bot esquiva perfecto
(950 saltos en 41 s) y no se come los frenazos de los charcos como un jugador normal.


`Bloque`, `MonticuloArena`, `Triplay` y `Zanja` ya tienen arte.

- **No salieron de Flow: están dibujados píxel a píxel desde un `RunCommand`.** Se
  evaluó recortarlos del fondo `Fondo_Obra_Cercano` (tiene ladrillos y grava de sobra),
  pero el recorte arrastra el suelo de atrás y no hay nada con la forma del triplay ni
  de la zanja. Dibujarlos da proporción exacta y transparencia limpia.
- Estilo: contorno oscuro de 2 px generado automáticamente (dilatación sobre lo opaco),
  relleno plano con un tono claro y uno oscuro, y la paleta que ya tenían de placeholder
  para que no cambie la lectura del juego.
- `Zanja` es el único cuya vista **no** llena la hitbox: el arte mide 2.6 de ancho
  (igual) pero 2.6 veces el alto de la caja y va desplazado 0.30 arriba, para que las
  varillas asomen por encima del hoyo. Se hizo con parámetros nuevos de `Vestir()`.
- Hitboxes verificadas sin cambios: 0.60x0.60, 1.20x0.45, 2.60x0.30, 0.70x2.50.

## 2026-11-02 — Arte: 37 imágenes integradas

El usuario generó el arte con Google Flow. Procesado y metido al juego.

- Pipeline hecho **dentro de Unity** (no hay PIL ni numpy): `Texture2D.LoadImage` →
  quitar fondo → recortar → `EncodeToPNG` en `Assets/Art/`.
- **Trampa que costó dos intentos:** `LoadImage` de un JPG crea la textura en RGB24,
  **sin canal alfa**. Poner alpha=0 no hacía nada y todo salía negro opaco (medido:
  0% transparente). Hay que copiar los píxeles a una `Texture2D` RGBA32 propia.
- **Segunda trampa:** mi primera fórmula de "magentez" se comía el Dino Pepto, que es
  rosa `(252,7,160)` sobre fondo magenta. Cambiado a distancia por canal contra la clave
  medida en las esquinas de cada imagen: quita el fondo y respeta el rosa.
- Los dos fondos de silueta tienen cielo magenta pero tierra abajo, así que su clave
  sale solo de las esquinas de arriba.
- Asignados: `Bano`, `TacoExtra`, `DinoPepto` y el jugador. La vista va en un hijo
  `Vista` escalado para llenar la caja de colisión, de modo que **las hitboxes
  calibradas no se tocan** — verificado: baño 1.00x2.00, taco 0.40x0.30, pepto 0.38x0.50.
- Faltan los 9 obstáculos (bloque, arena, triplay, zanja, andamio, bola, charco,
  mojado, viga): no se generaron y siguen como rectángulos de color.

## 2026-11-02 — Skills de proyecto y prueba de flujo completo

**Skills instaladas en `.claude/skills/`** (del proyecto, no globales), elegidas por lo
que de verdad costó tiempo en las sesiones anteriores:

- `obstaculo-nuevo` — receta de punta a punta para agregar un obstáculo o recogible,
  con `references/balance.md` (de dónde salen los números). Los dos bugs más caros del
  proyecto salieron de saltarse pasos de esa receta.
- `unity-mcp` — cómo cambiar escena y prefabs desde `Unity_RunCommand`, y sus trampas
  (sin foco no compila, el namespace del wrapper choca con `Image`, los objetos de
  escena no sobreviven a play mode).
- `bitacora` — la convención de estos dos archivos.
- `verify` — reescrita para cubrir solo conducir el juego corriendo, sin duplicar
  `unity-mcp`.

**Prueba de flujo completo**: un bot que juega la partida real decidiendo saltar o
agacharse por tiempo-al-impacto (así la bola, que va a 1.5x, se maneja sola).

- Primera corrida: el bot **esquivó todo** y aun así perdió por barra en el **metro 338
  de 400**. La calibración del aguante estaba mal porque la hice sobre una carrera
  **vacía** de 43 s; con obstáculos los charcos frenan y los tacos cobran.
- Ajustado: bajada 2.0 → **1.4/s**, taco −15 → **−10**.
- Segunda corrida: **gana**, 400/400 m en 44.2 s, con 47.9 de aguante y mínimo 37.4.
- Reinicio desde la pantalla final: limpio (timeScale 1, barra a ~100, récord conservado).
- Muerte por choque: mensaje correcto, separado del de la barra.

Lección: **calibra contra la partida real, no contra una pista vacía.** Y ojo, el bot
tampoco es un humano: esquiva perfecto, así que 1.4 puede haber quedado flojo.

## 2026-11-02 — Aguante, cronómetro, récord y Dino Pepto

Mecánica nueva: la barra de aguante (ganas de ir al baño) y el recogible que la recupera.

- `Aguante.cs` (nuevo): barra que baja sola 2/s desde 100. Al llegar a cero, `SeLaHizo`.
  **No se ligó a la velocidad a propósito**: como la meta es por distancia y la barra baja
  por tiempo, ir lento ya cuesta aguante solo. Una resta por frame y la tensión sale sola.
  Sus `static` se resetean en `Start()` — la misma trampa que ya nos mordió con `Speed`
  y con el contador de techo: sin eso reinicias con la barra en cero.
- `GameManager`: barra en el HUD (verde → ámbar → rojo), cronómetro, récord en
  `PlayerPrefs` y una segunda derrota separada de chocar ("¡TE LA HICISTE ENCIMA!").
  El récord solo se guarda al ganar.
- `SpeedZone`: campo `aguanteDelta`. No hizo falta componente nuevo — el Dino Pepto y el
  costo del taco son dos configuraciones más del mismo script.
- **El taco ahora cuesta 15 de aguante.** Antes era un acelerón gratis que agarrabas
  siempre; ahora es una apuesta: llegas antes pero pagas por adelantado.
- Prefab `DinoPepto` (+30, no toca la velocidad), al spawner desde los 120 m. Son 11 tipos.
- Los números salen de calcular la carrera perfecta: ~42 s, contra 50 s de barra.

Nota de herramienta: el `RunCommand` del MCP envuelve el código en el namespace
`Unity.AI.Assistant...`, donde `Image` choca con `Unity.AI.Image`. Hay que escribir
`using UIImage = UnityEngine.UI.Image;` o cualificar el tipo entero.

## 2026-11-01 — Buffer de salto y coyote time

Arreglo del bug que encontró la verificación: `Jump()` descartaba el toque en silencio.

- `PlayerController`: el salto ya no se ejecuta en el momento del toque. `RequestJump()`
  solo apunta la intención (`jumpBufferedUntil`), y `TryJump()` lo intenta cada frame
  desde `Update()`. Dos márgenes nuevos:
  - **buffer 0.12 s**: si en ese instante no se puede saltar, el toque no se pierde.
  - **coyote 0.10 s**: el suelo sigue valiendo un poco después de despegarse, que es lo
    que cubre el teletransporte de `StandUp()` (sube 0.22 u) y el parpadeo de contactos
    que causa `GroundScroller` al mover el suelo cada frame.
  `coyoteUntil` se pone a -1 al saltar, para que no haya doble salto.

Verificado conduciendo el juego en play mode (6 escenarios, todos OK):
- 3 saltos de cordura: 1.947 u cada uno.
- Andamio 4.5: se pasa agachado, vivo.
- **Salto justo después del andamio: 0.000 → 1.947** con `grounded=False`. Era el fallo.
- **Bola de cemento: se esquiva**, antes mataba.
- Dentro del túnel el salto sigue bloqueado (0.000) y no mata: la protección de techo
  no se rompió al meter el buffer.
- Doble toque en el aire: 1.947 total, no hay doble salto.

## 2026-11-01 — Verificación en ejecución (/verify)

Primera vez que se conduce el juego de verdad en play mode desde Claude, en vez de
razonar sobre el código. Resultados:

- El **andamio SÍ se puede pasar**: 0.68 s bajo un techo de 4.5, vivo. Y con un techo de
  12 (1.83 s, muy por encima de los 0.70 s de `crouchDuration`) también pasa, lo que
  confirma que `CeilingAbove()` funciona y que quitar el contador fue el arreglo correcto.
- El fallo real es otro y es **anterior**: `Jump()` descarta el toque cuando
  `IsGrounded()` es falso, y eso pasa justo al salir del andamio (porque `StandUp()`
  teletransporta al jugador 0.22 u hacia arriba) y también parado quieto (porque
  `GroundScroller` mueve el suelo cada frame y los contactos parpadean). Detalle y
  arreglo recomendado en `TAREAS.md`.
- Creada `.claude/skills/verify/SKILL.md` con cómo conducir el juego: lo que más cuesta
  descubrir es que **Unity no avanza frames ni recompila sin foco** (2 frames en 60 s).

## 2026-10-15 — Arreglo del salto bloqueado (contador de techo)

- **Bug: tras el primer andamio el salto quedaba muerto toda la partida.** Por eso también
  parecía fallar con la bola de cemento: no era la bola, era que el salto ya no funcionaba
  desde antes.
- Causa: `ceilingCount` en `PlayerController` sumaba en `OnTriggerEnter2D` y restaba en
  `OnTriggerExit2D`. Alguna salida no llegaba a dispararse (el obstáculo se destruye al
  salir de pantalla) y el contador se quedaba por encima de cero para siempre.
- Arreglo: **quitado el contador**. Ahora `CeilingAbove()` mide en el momento con
  `Physics2D.OverlapBox` sobre la franja que el cuerpo ocuparía al levantarse (de la cabeza
  agachado a la cabeza de pie) y busca algo con tag `Obstacle`. Sin estado, no se puede
  desincronizar: si el obstáculo ya no está, la consulta da falso sola.
  Solo se consulta estando agachado, así que no estorba al salto normal.
- Borrados `LowCeiling.cs` y el hijo `TechoBajo` del prefab: ya no hacen falta.
  Al andamio le queda un solo collider (`Techo`, tag `Obstacle`).
- Verificado con consultas de física en el editor: suelo limpio → falso · bajo el andamio →
  verdadero · pasado el andamio → falso · **andamio destruido → falso** (este último es
  justo el caso que el contador no sabía manejar).

Lección: para "¿tengo algo encima?" conviene preguntar, no llevar la cuenta.

## 2026-10-15 — Arreglo del andamio

- **Bug: el andamio era imposible de pasar.** Le había puesto un hijo `PataIzq` con
  collider y tag `Obstacle` — un poste del suelo a la viga en la entrada del túnel.
  Te agacharas o no, chocabas con el poste. Además el salto se bloqueaba justo ahí
  (zona `LowCeiling`), así que parecía que el juego no respondía.
- Quitada la pata. En su lugar, montantes decorativos ARRIBA de la viga, sin collider.
- En el andamio solo quedan dos colliders: `Techo` (tag `Obstacle`, mata de pie) y
  `TechoBajo` (sin tag, solo impide levantarse). El paso quedó libre.
- Verificado con captura: siluetas agachadas pasan con holgura, de pie no cabe.
- Anotada en `TAREAS.md` la decisión pendiente de estructura de nivel
  (cuántos obstáculos, aleatorio vs diseñado vs mixto por tramos).

## 2026-10-15 — Zanja, andamio, taco y bola de cemento

Cerrado el plan de obstáculos. Todo hecho desde el editor con el MCP de Unity.

- `ObstacleSpawner`: campo `minDistance` por tipo y filtrado en `SpawnObstacles()`.
  Los tipos se van abriendo con la distancia en vez de aparecer todos desde el segundo 0.
  Reparto: bloque/arena/triplay 0 m · cemento y mojado 40 · zanja 60 · taco 80 ·
  viga 100 · andamio 150 · bola 250.
- `Zanja`: 2.6 de ancho, baja. Mecánicamente es un obstáculo de salto, pero ancho a
  propósito para exigir un salto comprometido. Como placeholder se ve como barra oscura;
  solo leerá como hoyo cuando tenga arte.
- `AndamioBajo`: techo de 4.5 (tag Obstacle, mata de pie) + hijo `TechoBajo` invisible con
  `LowCeiling` (sin tag, no mata). `PlayerController` cuenta cuántos `LowCeiling` tiene
  encima y mientras haya alguno no se levanta ni salta: en un túnel largo se levantaría a
  medio camino y moriría. El andamio NO agacha solo — agacharse a tiempo sigue siendo
  del jugador; la zona solo impide levantarse.
- `TacoExtra`: reusa `SpeedZone` con `destroyOnTouch` nuevo (×1.35 por 2.5 s). No hizo falta
  script aparte.
- `BolaCemento` + `RollingBall.cs`: rueda a `Speed × 1.5`, o sea más rápido que el mundo.
  Collider de círculo a propósito: girar no le cambia la forma.
- Verificado con captura de escena: de pie la cabeza queda en -0.096 y el techo del andamio
  en -0.419 (choca); agachado la cabeza queda en -0.539 (pasa con 0.12 de holgura).
- Son 10 tipos, más que el tope de ~8 que nos pusimos. Se sostiene porque `minDistance`
  hace que nunca estén todos activos a la vez: 3 al inicio, 7 a media partida, 10 al final.
- Falta probarlo jugando.

## 2026-10-15 — Modificadores de velocidad (cemento y piso mojado)

Primer bloque del plan de obstáculos. Hecho directo en el editor con el MCP de Unity.

- `ObstacleSpawner`: `Speed` ahora es `baseSpeed * SpeedFactor`. `baseSpeed` es la
  progresión de dificultad de siempre; `SpeedFactor` es el modificador temporal.
  Como `Speed` sigue siendo el valor final, `GroundScroller` y `ObstacleMovement`
  no se tocaron. API nueva: `ApplySpeedFactor(factor, duración, etiqueta, color)`.
  Ojo: los `static` sobreviven al recargar la escena, así que `Start()` los resetea
  a mano (si no, el modificador se quedaba pegado al reiniciar tras morir).
- `SpeedZone.cs` (nuevo): trigger que al pisarlo aplica el modificador. No mata porque
  va con tag `Untagged` — `PlayerController` solo muere con tag `Obstacle`.
  Como solo dispara al pisarla, se puede saltar la zona para evitarla (o para perdérsela).
- `GameManager`: campo `modifierText`, texto arriba al centro con la etiqueta y los
  segundos restantes, coloreado. Sin esto el frenón se siente a bug y no a mecánica.
- Prefabs `CharcoCemento` (gris, x0.6 por 1.5 s) y `PisoMojado` (azul, x1.4 por 2 s),
  1.8 × 0.12, apoyados en el suelo en y=-0.922. Agregados al spawner: 6 tipos en total.
- Verificado que el collider de la zona solapa con el del jugador (si no, no dispararía).
- Falta probarlo jugando.

## 2026-10-15 — Viga probada y plan de obstáculos nuevos

- El usuario probó la viga de grúa: funciona correctamente. Tarea cerrada.
- Decidido el plan de obstáculos nuevos (ver `TAREAS.md`). La idea central: además de los
  obstáculos que matan al tocarlos, meter una segunda categoría de **modificadores de
  velocidad** que no matan (cemento = lento, piso mojado = rápido).
  Funciona solo porque se gana por distancia y `Speed` mueve el mundo entero: ir lento da
  más tiempo de reacción pero retrasa el baño, e ir rápido llega antes pero complica esquivar.
  El efecto "malo" vuelve el juego fácil y el "bueno" lo vuelve difícil, así que se balancea solo.
- Tope de ~8 tipos en total: el spawner elige uniforme al azar y cada tipo extra diluye al resto.

## 2026-10-07 — Viga de grúa

- Nuevo obstáculo elevado: una grúa suelta una viga que cae y queda colgando a la altura
  de la cabeza, así que hay que agacharse.
- `HangingBeam.cs` (nuevo): reemplaza a `ObstacleMovement` en la viga. Aparece 5 u más arriba,
  se suelta al llegar a x=8, cae con gravedad propia y rebota un poco al tensarse el cable
  (nunca baja de la altura final, para que agacharse siempre funcione).
- `Editor/RunnerSetup.cs`: menú **RunnerDino > Agregar viga de grúa**, que crea `Prefabs/Viga.prefab`
  (viga amarilla 2×0.3 + cable con collider, para que no se pueda saltar) y la agrega al spawner.

## 2026-10-07 — Prueba jugando

- El usuario probó el juego: salto, agachado, obstáculos, baño y reinicio funcionan bien.
  Fase de mecánicas básicas cerrada.
- Verificado que todos los `.cs` ya están en UTF-8.

## 2026-10-06 — Escena configurada

- Ejecutado **RunnerDino > Configurar escena** desde Claude (MCP de Unity). Sin errores.
- Prefabs creados: `Bloque` (y=-0.68), `MonticuloArena` (y=-0.76), `Triplay` (y=0.83), `Bano`.
  Suelo en y=-0.98, altura del dino 0.89.
- Corregidos valores viejos guardados en la escena: velocidad inicial 4→6, máxima 8→11,
  aumento cada 0.5 s→1 s, grupo 30%→25%, separación 1.5→1.2.
- Queda 1 solo `ObstacleSpawner` en la escena (en `ObstaclesContainer`).
- Pendiente: prueba jugando (Unity no avanza frames con la ventana en segundo plano).

## 2026-10-06 — Mecánicas básicas del runner

**Herramientas**
- Creados `TAREAS.md` (tareas + análisis del proyecto) y `HISTORIAL.md` (este archivo).
- Instalada la skill **PonyTail** (DietrichGebert/ponytail v4.13.0, MIT) en `.claude/skills/`
  (solo las skills: `ponytail`, `-audit`, `-debt`, `-gain`, `-help`, `-review`; sin hooks).

**Código**
- `PlayerController.cs`: reescrito como runner.
  - Tap (soltar sin deslizar) = salto; swipe hacia abajo = agacharse 0.7 s
    (en el aire hace caída rápida). Teclado en editor: Espacio/↑/W saltar, ↓/S agacharse.
  - Detección de suelo con `Rigidbody2D.IsTouching` + filtro de normales.
  - Agacharse encoge y baja al personaje para que los pies sigan en el suelo.
  - Choca con tag `Obstacle` → muere; con tag `Finish` (baño) → gana.
- `ObstacleSpawner.cs`: lista de tipos de obstáculo (prefab + altura + si permite grupos),
  intervalo aleatorio 1–2.2 s, velocidad progresiva 6→11, y al recorrer `goalDistance`
  (400 m) deja de generar obstáculos y aparece el baño.
  Expone `ObstacleSpawner.Speed` como velocidad única del mundo.
- `ObstacleMovement.cs`: solo mueve a `Speed` y destruye fuera de pantalla
  (antes pisaba la velocidad del spawner).
- `GroundScroller.cs`: usa `Speed` del spawner en vez de su propia velocidad.
- `GameManager.cs`: HUD "Baño: N m", pantalla de victoria/derrota, congela el mundo
  (`Time.timeScale = 0`) y reinicia con tap o Espacio. Arreglado el score que nunca subía.
- `Editor/RunnerSetup.cs` (nuevo, de un solo uso): menú **RunnerDino > Configurar escena**
  que quita el spawner recursivo del prefab, crea los prefabs placeholder
  `Bloque`, `MonticuloArena`, `Triplay` y `Bano`, conecta el spawner, ajusta jugador
  (gravedad 3, rotación congelada) y la UI.

## 2026-10-05 — Estado inicial

Proyecto Unity 6.3 LTS con URP 2D. Prototipo con jugador que se movía arriba/abajo,
spawner de obstáculos y score. Ver bugs detectados en `TAREAS.md`.
