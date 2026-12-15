# Tareas — RunnerDino

Concepto: un dinosaurio albañil comió tacos que le cayeron pesados y corre por una
construcción para llegar al baño. Estilo "dino runner" para móvil.

- **Control:** tocar la pantalla = saltar · deslizar hacia abajo = agacharse.
- **Obstáculos de suelo:** bloques de construcción, montículo de arena (se saltan).
- **Obstáculos elevados:** gente cagando en triplay y vigas que suelta una grúa
  y quedan colgando (se esquivan agachándose).
- **Gana:** al llegar al baño. **Pierde:** al chocar con un obstáculo.

Leyenda: `[ ]` pendiente · `[~]` en progreso · `[x]` hecho

## Análisis inicial (2026-10-06)

Unity 6000.3.16f1 (6.3 LTS), URP 2D, Input System 1.19, TextMesh Pro.
Escena única `Assets/Scenes/SampleScene.unity`. Todo con sprites cuadrados de placeholder.

Bugs encontrados en el código original:

1. `Obstacle.prefab` tenía un `ObstacleSpawner` que se referenciaba a sí mismo →
   cada obstáculo generaba más obstáculos (crecimiento exponencial).
2. `spawnIntervalMin/Max` negativos (-0.8 / -2) → spawneaba un obstáculo cada frame.
3. `ObstacleMovement.Start()` sobreescribía la velocidad que ponía el spawner (siempre 4).
4. El score nunca subía: `(int)(Time.deltaTime * 10)` siempre es 0.
5. El jugador se movía arriba/abajo con W/S (no era un runner) y no podía saltar.
6. Agacharse escalaba el sprite desde el centro → los pies quedaban flotando.
7. `Canvas` con escala 0,0,0 y `gameOverText` sin asignar → UI invisible.
8. Al morir el mundo seguía moviéndose (suelo y obstáculos).
9. El repositorio git tiene la raíz en `D:\` (todo el disco) y no hay `.gitignore` de Unity.
10. Archivos `.cs` guardados en Latin-1 (acentos rotos `�`).

## Mecánicas básicas (runner)

- [x] Salto con tap (y Espacio/↑ en editor)
- [x] Agacharse con swipe abajo (y ↓/S en editor); en el aire hace caída rápida
- [x] Obstáculos de suelo (bloque, montículo de arena) y elevados (triplay)
- [x] Spawner con varios tipos de obstáculo, intervalo aleatorio y dificultad progresiva
- [x] Velocidad única para suelo y obstáculos
- [x] Meta: aparece el baño al recorrer la distancia objetivo → victoria
- [x] Game over al chocar; reinicio con tap/Espacio
- [x] HUD: distancia restante al baño; textos de victoria/derrota
- [x] Arreglar los bugs 1–8 del análisis
- [x] Prueba jugando: mecánicas validadas sin problemas (2026-10-07)
- [x] Viga de grúa: cae y queda colgada a la altura de la cabeza (probada 2026-10-15)

## Obstáculos nuevos (plan 2026-10-15)

Objetivo: llegar a ~8 tipos en total, no más. El spawner elige al azar uniforme, así que
cada tipo extra diluye a los demás; con demasiados ninguno se siente característico.

Dos cosas del sistema, antes de los obstáculos:

- [x] `Speed` con multiplicador temporal (hoy es `static` y solo la escribe el spawner).
      Ojo: `distance` se acumula con `Speed`, así que ir lento retrasa de verdad el baño.
- [x] Mostrar el modificador activo en pantalla (tinte en la orilla o icono en el HUD).
      Sin feedback visible, que el mundo se frene se siente a bug, no a mecánica.
- [x] Campo "distancia mínima" en `ObstacleType` + `if` en `SpawnObstacles()`, para que
      los tipos se vayan abriendo (bloques desde el inicio, viga a los 100 m, bola a los 250 m)
      en vez de que todo aparezca desde el segundo 0.

Los obstáculos, en orden de implementación:

- [x] **Charco de cemento fresco** — modificador: lento ~60% por 1.5 s. Trigger sin collider
      sólido, no mata. (La arena NO sirve para esto: ya es un obstáculo de salto.)
- [x] **Piso mojado / manguera rota** — modificador: rápido ~140% por 2 s (resbalón).
- [x] **Zanja con varillas** — el único obstáculo donde *no* saltar te mata. No hace falta
      romper el suelo: basta un rectángulo oscuro con trigger.
- [x] **Andamio bajo** — tramo largo por el que se corre agachado. Requiere agachado
      sostenido (hoy `crouchDuration` es fijo en 0.7 s).
- [x] **Taco extra en el suelo** — coleccionable de riesgo: acelera. Conecta la mecánica
      con la premisa; da una razón para bajar a recoger algo en vez de solo esquivar.
- [x] **Bola de cemento de la revolvedora** — rueda hacia el jugador *más rápido* que el
      mundo, así que hay que saltar antes de lo que dice el instinto. Para el tramo final.

Ideas descartadas por ahora (no borrar, por si hacen falta): aceite que impide agacharse,
ladrillo que cae con sombra de aviso, tablón giratorio del trabajador, cable con chispas,
perro de obra, carretilla, costales apilados.

## Aguante, cronómetro y Dino Pepto (2026-11-02)

El aguante son las ganas de ir al baño: baja sola con el tiempo y si llega a cero se la
hace encima. No hace falta ligarla a la velocidad: como la meta es por **distancia**
(400 m) y la barra baja por **tiempo**, ir lento ya cuesta aguante por geometría.

Números, calculados sobre una carrera perfecta de ~42 s
(velocidad 6→11 subiendo 0.2/s: 210 m en los primeros 25 s, los 190 restantes a 11 m/s):

| | valor |
|---|---|
| Barra máxima | 100 |
| Bajada | 1.4 / s → 71 s de barra |
| Sobrante en partida real | ~48 (medido con bot) |
| Taco | −10 |
| Dino Pepto | +30 |

- [x] `Aguante.cs`: barra, bajada, `Sumar()` y derrota. Resetea sus `static` en `Start()`.
- [x] Barra en el HUD con color verde → ámbar → rojo
- [x] Cronómetro y récord (`PlayerPrefs`, clave `MejorTiempo`). El récord **solo cuenta
      si ganas**: no hay marca de una partida perdida.
- [x] Segunda derrota en `GameManager`: "¡TE LA HICISTE ENCIMA!" separada de chocar
- [x] `aguanteDelta` en `SpeedZone` (no hizo falta componente nuevo)
- [x] Taco con −15: deja de ser acelerón gratis y pasa a ser una apuesta
- [x] Prefab `DinoPepto` (+30, no toca la velocidad), al spawner desde los 120 m

Pendiente de esta mecánica:

- [x] Calibrar la bajada (cerrado con el paso 7, 2026-11-05). Historia: primer intento 2.0/s: un bot que **esquivó todo** perdió por
      barra en el metro 338 de 400, porque calibré contra una carrera vacía (43 s) y no
      contra una real (~45 s con charcos y tacos). Bajado a 1.4/s + taco a −10: ahora el
      bot gana con 47.9 de sobra y nunca bajó de 37.4.
      **Eso ya puede ser demasiado flojo**: si nunca te acercas a cero, la barra no muerde.
      Siguiente número a probar: **1.7/s**. Segunda medición (2026-11-02, con arte):
      ganó en 41.2 s con aguante final 56.5 y **mínimo también 56.5**, o sea que la
      barra nunca se acercó a cero. Confirma que 1.4 quedó flojo. Pero decídelo jugando tú — el bot esquiva
      perfecto (1047 saltos en 44 s) y no representa a un humano. Calibrar contra un
      corredor no representativo es justo el error que ya cometí una vez.
- [ ] Colocación fina del Dino Pepto: debería estar en sitios **arriesgados** (bajo un
      andamio, entre obstáculos) para que recogerlo sea una decisión y no un trámite.
      Depende de la decisión de estructura de nivel, más abajo.
- [ ] Idea para después: que chocar **quite aguante en vez de matar**. Convertiría el
      juego de "corrida perfecta o reinicias" a "administra un recurso", que en móvil
      aguanta mucho mejor. Decidirlo antes de meter arte.
- [ ] El nombre `SpeedZone` se quedó corto (ya toca velocidad y aguante). Deuda menor.

## Campaña: 15 niveles con historia (pendiente grande)

Objetivo: **mínimo 15 niveles**, cada uno con su trozo de historia ilustrado.
Es, de lejos, la tarea más grande que hay apuntada: más trabajo que todo lo hecho
hasta ahora junto. Conviene partirla y no empezar por el nivel 1 de 15.

### Lo que obliga a cambiar antes

- [x] **Los niveles son datos** (paso 1, 2026-11-02). `NivelData` (ScriptableObject) con
      distancia, curva de velocidad, ritmo y roster. `ObstacleSpawner` lo aplica en
      `Start()`. `Assets/Niveles/Nivel_01.asset` = la calibración de siempre, copiada
      valor por valor. **Roster vacío = todos los tipos**, así el nivel 1 se comporta
      igual que antes del refactor.
      Las alturas de los obstáculos (`spawnY`, `allowGroups`, `minDistance`) NO van en el
      nivel: salen de la geometría de la escena y son iguales en todos. Ver `DECISIONS.md`.

Decisiones tomadas (2026-11-02), detalle en `DECISIONS.md`:
niveles como datos · patrones de 3-5 encadenados al azar · roster por nivel ·
historia en pantalla entre niveles · tiempo + estrellas 1-3 · desbloqueo lineal ·
último nivel más largo y difícil · aguante se calibra al final, con multiplicador
por nivel sobre una base global para no recalibrar 15 veces.

- [x] **Paso 2: patrones** (2026-11-03). `PatronData` con lista de (prefab, offsetX) y
      dificultad 1-5. `ObstacleSpawner` suelta un tramo entero en vez de un obstáculo
      suelto; un tramo vale si **todos** sus prefabs están abiertos por distancia y
      permitidos por el roster, y su dificultad cae en el rango del nivel.
      15 tramos en `Assets/Patrones/`, todos validados contra la física medida.
      Medido con el bot: distancia media **142 → 346 m**, y la primera victoria.
      Queda abierto: 3 de 5 muertes siguen siendo contra un `Bloque`, dos de ellas sin
      haber saltado (parecen artefacto del bot, no del diseño). Confirmar jugando.
- [x] **Cable de la viga devuelto** (2026-11-05), con su colisión: sin él la viga se podía
      saltar por encima en vez de agacharse.
- [x] **Regla de espaciado: validador permanente** (2026-11-04) en
      `Assets/Editor/ValidadorPatrones.cs`. Lo que sigue es el texto viejo de la tarea: El mínimo entre dos
      obstáculos NO es el tiempo de reacción, es el **vuelo del salto (0.748 s medidos)**.
      Hoy ese número vive en el comando que reespació los tramos, que no queda en el
      proyecto. Debería ser un validador en `Assets/Editor/` que se pueda volver a correr
      al añadir tramos, o el paso 6 (producir 15 niveles) lo romperá sin avisar.
- [x] **Paso 3: progreso** (2026-11-04). `Progreso.cs`: desbloqueo lineal, mejor tiempo
      por nivel y estrellas 1-3 calculadas contra `NivelData.TiempoNeutro`.
- [x] **Paso 4: pantalla de historia** (2026-11-04). `PantallaHistoria.cs`, sale al ganar.
- [x] **Paso 5: selector de niveles** (2026-11-04). Panel en la misma escena, rejilla 5×3,
      y el final de partida con los botones "Otra vez" y "Niveles".
      Rediseñado el mismo día con estilo de obra (skill `interfaz-cartoon` + `UICartoon.cs`).
- [x] **Tipografía cartoon** (2026-11-04): Lilita One en menú y final de partida.
- [x] **HUD con Lilita One** y contraste: distancia y tiempo son texto blanco fino sobre
      cielo claro. Cambiar fuente + contorno compartido, o ponerles una placa de cartel.
- [x] **Panel detrás del cartel de final**: hoy flota sobre el fondo y el dino muerto lo
      tapa. Un cartel de obra (mismo estilo que el menú) con el texto dentro.
- [x] **Tamaño del dino en móvil**: ocupa ~9% del alto de pantalla. Probarlo en un
      teléfono antes de decidir; agrandarlo obliga a revisar cámara, spawn y parallax.
- [ ] **Simetría del parallax**: el espejado alterno deja dos grúas gemelas a cada lado.
      Se arregla con una imagen de fondo que sea tileable de origen (no espejada).
- [x] **Paso 6: los 15 niveles** (2026-11-04). Números, rosters y remates (borrador).
- [ ] **⭐ Revisar los remates** de `HISTORIA.md`: son una propuesta, el tono es del usuario.
- [x] **14 ilustraciones de historia** (2026-11-05), en `Assets/Art/Historia/`, asignadas.
- [ ] **⭐ Rehacer la del nivel 4** (opcional): `Historia_Fila` es la única sin el dino
      (sale un albañil humano). Prompt dado en la conversación.
- [x] **Intro antes del nivel 1** (2026-11-05): 6 viñetas, sale la primera vez, SALTAR,
      botón HISTORIA en el menú. Ver HISTORIAL.
- [x] **Intro revisada por el usuario** (2026-11-07): textos, ritmo y SALTAR, todo bien.
- [x] **Más tramos** (2026-11-05): 16 → 33. Arranque del nivel 6+ con 4-7 tramos posibles
      en vez de 2; niveles 10 (d3-4), 13 (d3-5) y 14 (d4-5) con rango propio. Ver HISTORIAL.
- [x] **Tramos nuevos probados por el usuario** (2026-11-07): "los niveles están bien".
- [x] **Paso 7: aguante calibrado** (2026-11-05) con `SimuladorAguante` + rescate de Pepto
      (umbral 0.15). Medio pierde 2% → 15%, perfecto 0%. Ver HISTORIAL y D14.
- [x] **Barra probada jugando** (2026-11-07): el usuario da los niveles por buenos.
- [x] ~~Las estrellas se separan por muy poco tiempo~~ → resuelto con D17 (barra cuenta).
- [x] **Sistema de sonido** (2026-11-05): objeto `Sonido` en la escena, con un hueco por
      efecto y dos músicas (menú / partida). Vacío = no suena.
- [ ] **⭐ Archivos de audio** (.wav u .ogg, cortos) para arrastrar al objeto `Sonido`:
      salto, agacharse, choque, Pepto, taco, charco, piso mojado, victoria, "se la hizo",
      tripa (ruge al bajar del 25 %), botón; música de menú y música de partida (en bucle).
- [x] **Pantalla de opciones** (2026-11-05): volumen de música y efectos, borrar progreso
      con doble toque. Botón OPCIONES en el menú.
- [x] **Estrellas: llegar + RÁPIDO + AGUANTE** (2026-11-05, elegida la opción a). Ver D17.
- [x] **Estrellas probadas por el usuario** (2026-11-07): "bastante justas".
- [x] **Modo infinito** (2026-11-05): botón INFINITO en el menú, sin barra, récord de
      distancia, rampa de dificultad en 1500 m. Ver HISTORIAL y D16.
- [x] **Infinito probado por el usuario** (2026-11-07): la dificultad creciente con la
      distancia le gusta; sin barra está bien.
- [x] **Objetos flotando ~2 px sobre el suelo** (2026-11-07): arreglado. Ver HISTORIAL.
- [x] **Cuadros de "correr agachado"** (2026-11-07): 4 cuadros integrados.
- [x] ~~Los 4 cuadros generados no movían los pies~~ (medido: pie trasero idéntico en los
      4) → sustituidos por 6 cuadros de zancada deformando un solo dibujo. Ver HISTORIAL.
- [x] **Mantener agachado en el móvil** (2026-11-08): deslizar hacia abajo y no soltar
      el dedo = seguir agachado (como mantener la flecha). APK 1.2.
- [x] **⭐ Probar en el móvil (APK 1.2)** el deslizar-y-mantener en tramos de techos
      seguidos.
- [x] **Tutorial del nivel 1** (2026-11-08): congela antes del primer bloque y del
      primer triplay y espera el gesto correcto. APK 1.1 compilada. Ver HISTORIAL.
- [x] **⭐ Probar el tutorial en el móvil (APK 1.1)** y decir si el salto y el agachado
      quedan claros. Si el control sigue sin sentirse bien, alternativa: dos botones en
      pantalla (izquierda AGACHAR, derecha SALTAR) en vez de gestos.
- [x] **Primera APK** (2026-11-07): `Builds/DinoRunner.apk`, 71 MB. Ver HISTORIAL.
- [x] **⭐ Instalar la APK en el móvil y probar**: salto, deslizar para agacharse, tamaño
      del dino, pausa al salir de la app, rendimiento.
- [ ] **Reducir el tamaño de la APK** (71 MB es mucho para este juego): sprites del dino
      sin compresión, y el paquete de IA del editor (Sentis) mete sus shaders en el build.
- [x] **Menú de pausa** (2026-11-07): botón II, Escape/P/atrás, CONTINUAR con 3-2-1,
      REINICIAR, NIVELES, pausa sola en segundo plano. Ver HISTORIAL.
- [x] **⭐ Probar la pausa en el móvil** (sobre todo salir de la app y volver).
- [x] **Agachado con zancada de verdad** (2026-11-07): 4 cuadros nuevos del usuario hechos
      EDITANDO la misma imagen (prompts de edición). Ver HISTORIAL.
- [x] **⭐ Ver en el juego si el agachado se ve bien corriendo.**
- [x] (notas de diseño originales del modo infinito, ya aplicadas):
      - Casi todo existe ya: tramos validados, puertas de distancia y rampa de velocidad.
        Sería un `NivelData` especial sin baño (meta infinita) y roster completo.
      - La dificultad tiene que seguir subiendo con la distancia, no quedarse en la del
        nivel 15: subir `dificultadMax`, bajar el respiro y, pasado cierto punto, la
        velocidad máxima. **Ojo:** a más velocidad, el validador exige más hueco entre
        obstáculos (usa la velocidad máxima de peor caso). Hay que revisar los tramos.
      - Decidir si la barra de aguante juega aquí. Con barra, la partida acaba también por
        no aguantar; sin ella es el clásico puro. Puede ser una opción del modo.
      - Récord propio (mejor distancia), separado del progreso de la campaña.
      - Entrada desde el menú: un cartel aparte en la pantalla de niveles.
- [x] Piso mojado revisado (2026-11-05) con 20 partidas reales: sale lo esperado (1.90 por
      partida frente a 1.46 simulado). Lo de antes era azar con 3 partidas.
- [x] **Animación del dino más fluida** (2026-11-05): estirar/aplastar, inclinación en el
      aire y cadencia de carrera según velocidad. Solo dibujo.
- [x] **Decisión de estructura cerrada** (2026-11-03): **(c) mixto por tramos**,
      ya implementado en el paso 2. Un nivel elige rango de dificultad + roster; los
      tramos compatibles salen por composición, no listados a mano nivel por nivel.

### La historia

El motor cómico ya está en la premisa: el dino **siempre llega al baño y siempre pasa
algo**. Cada nivel es un fracaso distinto, y la urgencia sube. Ejemplos para arrancar:

ocupado · sin papel · fuera de servicio · la grúa se lo lleva colgando · hay fila ·
se lo gana otro peón por un segundo · está en el piso 20 y no sirve el elevador ·
lo están limpiando · se cayó dentro el casco · es el baño de mujeres...

- [x] Escribir los 15 remates y **ordenarlos por escalada** (borrador en `HISTORIA.md`). El 15 tiene que
      ser el peor y el final tiene que pagar la espera.
- [x] (= las 14 ilustraciones, más arriba) Mismo estilo que el resto (pixel art con aire
      cartoon). Prompts: misma plantilla que los assets, pero en formato escena 16:9
      con el dino actuando la escena, no en pose neutra.

### Orden recomendado

1. Convertir el nivel actual en `NivelData` y que el juego lo lea de ahí. **Un solo
   nivel, funcionando igual que hoy.** Si esto no queda limpio, los 15 duelen.
2. Hacer el nivel 2 solo con datos distintos, sin tocar código. Esa es la prueba real.
3. Selector + progreso guardado + pantalla de historia, con 2 niveles.
4. Recién entonces producir del 3 al 15 en serie.

El riesgo de hacerlo al revés es diseñar 15 niveles y descubrir en el 12 que el sistema
no aguanta y hay que rehacerlos.

## Pendiente

- [x] Probar jugando los 6 obstáculos nuevos y ajustar números

- [x] **BUG (verificado y ARREGLADO 2026-11-01): `Jump()` se tragaba la entrada.** Es la causa real de
      "el andamio no se puede esquivar" y "la bola no me deja brincar". El andamio SÍ se
      pasa agachado (verificado); lo que falla es el salto justo después.
      `Jump()` empieza con `if (!IsGrounded()) return;` y descarta el toque en silencio.
      Dos formas de que `IsGrounded()` sea falso en el peor momento:
      1. `StandUp()` hace `transform.position += Vector3.up * gained * 0.5f`, o sea
         teletransporta al jugador 0.22 u hacia arriba y lo despega del suelo. Durante
         ~0.1-0.2 s después de levantarse NO se puede saltar. Es exactamente el instante
         en que sales del andamio y quieres saltar.
      2. Parado quieto también parpadea: medido `grounded=True` un frame y `False` al
         siguiente. `GroundScroller` mueve el suelo con `transform.Translate` cada frame,
         así que los contactos se recalculan y `rb.IsTouching` da falso de vez en cuando.
      Es **anterior** a los obstáculos nuevos (`IsGrounded`, `GroundScroller` y `StandUp`
      son del 2026-10-06); los obstáculos nuevos solo lo hicieron visible.
      Arreglado con **buffer de salto (0.12 s) + coyote time (0.10 s)**: el toque ya no
      se ejecuta en el momento, se apunta y se reintenta cada frame. Verificado en
      ejecución: salto tras el andamio 0.000 → 1.947, y la bola se esquiva.

- [x] **Estructura del nivel decidida y construida** (2026-11-03). Era la opción
      **(c) mixto por tramos**: 15 `PatronData` validados que el nivel encadena al azar.
      Las tres preguntas que bloqueaban quedaron contestadas:
      - *¿Cuántos obstáculos por nivel?* No se fija un número: lo fija el ritmo. Un tramo
        mide lo que mide y entre tramos va un respiro de 0.85-1.6 s.
      - *¿Aleatorio, diseñado o mixto?* Mixto. Ver `DECISIONS.md` D3, D7, D9 y D11.
      - *¿Un nivel de 400 m o varios?* Varios: `distanciaMeta` es dato por nivel.
      El texto largo de las opciones está en `HISTORIAL.md` y `DECISIONS.md`.

- [x] Probar en dispositivo Android/iOS (umbral de swipe, sensación del salto)
- [~] **Arte.** El usuario generó 37 imágenes con Google Flow (2026-11-02). Procesadas
      a PNG con transparencia en `Assets/Art/Sprites` y `Assets/Art/Fondos`.
      - [x] Dino: idle, correr (4 tiras), salto, agachado, muerte
      - [x] Baño (meta), taco, Dino Pepto
      - [x] Recogibles para el futuro: papel, sal de uvas, agua, té
      - [x] Fondos: lejano (cielo recortado), obra cercana, andamios con peones
      - [x] Peones de fondo (hoja de 4) y peón con pala — **retirados de la escena**
        el 2026-11-03 a petición del usuario; los sprites siguen en el proyecto
      - [x] Historia: la fila del baño (2 versiones)
      - [x] Asignados al juego: `Bano`, `TacoExtra`, `DinoPepto` y el jugador (idle).
            La vista va en un hijo `Vista` para **no tocar las hitboxes ya calibradas**.
      - [x] `Bloque`, `MonticuloArena`, `Triplay` y `Zanja`: **dibujados por código**
            (2026-11-02), no generados con Flow. Pixel art con contorno oscuro y dos
            tonos, en la paleta que ya tenían de placeholder. Ventaja: proporción exacta
            de cada hitbox y transparencia perfecta. Si algún día salen de Flow, es
            cambiar el sprite y ya — la vista va en el hijo `Vista`.
      - [x] `BolaCemento` dibujada por código (esfera con volumen, picaduras y grietas).
      - [x] **Piso de obra** (2048x358, 8 tramos idénticos) + `GroundScroller` que adelanta
            un tramo exacto en vez de volver al inicio, para que el scroll no dé un salto.
      - [x] **Fondo con parallax**: `Fondo_Ciudad` (imagen 41) + `Parallax.cs` con copia
            espejada, factor 0.18.
      - [x] **Arte de `AndamioBajo`, `CharcoCemento`, `PisoMojado` y `Viga`** montado
        (2026-11-05), más un tramo de cable repetible para viga y andamio.
            Siguen como rectángulos de color.
      - [x] **Tres capas de parallax**: ciudad 0.18 · peones 0.40 · suelo 1.0.
      - [x] **Peones de fondo** (3) desaturados y oscurecidos, detrás de la valla.
      - [ ] La imagen de andamios no sirve de capa media (casi no tiene cielo). Si se
            quiere una cuarta capa, hay que generarla **sobre fondo magenta**, como los
            sprites, no como escena con cielo.
      - [x] Ciclo de correr cortado en 6 cuadros (`CorrerB_0..5`) desde la tira 39,
            con las marcas de línea de piso quitadas.
      - [x] `DinoSprite.cs`: sprite por estado, escala uniforme (ya no se deforma) y
            anclado por los pies. La tira 38 no se pudo cortar: sus cuadros casi se tocan.
      - [x] **Comprobar jugando** que al agachar sale `Dino_Agachado` y al saltar
            `Dino_Salto`. La lógica está puesta pero la prueba automática no logró
            disparar esos estados.
      - [x] Parallax montado (2026-11-03). Quedó **una** capa (`FondoCiudad`): la de
            peones la retiró el usuario. `Parallax` calcula cuántas copias hacen falta
            según el ancho de la cámara.
- [x] (cubierto por "Animaciones con prompts") Animaciones (correr, saltar, agacharse, morir) con 2D Animation
- [x] (duplicado de "Archivos de audio") Sonidos (salto, choque, victoria, música)
- [x] Pantalla de inicio / menú — hecha con el paso 5
- [x] Fondo con parallax (construcción) — ver arriba
- [ ] **Decidir los tres plugins pendientes** (2026-11-04). Pedidos pero NO instalados
      porque cada nombre lo usan varios repos distintos sin relación entre sí, y
      instalar un plugin ejecuta su código:
      - **anti-slop**: al menos 7 repos con ese nombre y propósitos distintos (prosa,
        código, diseño web, seguridad). Hay que elegir cuál.
      - **Thermos**: 4 ports del plugin de Cursor; el más mantenido es
        `LayZeeDK/thermos-claude-plugin` (MIT). Hace revisión de rama con subagentes.
      - **OmniRoute**: no es una herramienta, es una **pasarela de inferencia**: redirige
        `ANTHROPIC_BASE_URL` a un gateway local que reparte a ~375 proveedores. Las
        conversaciones y el código del proyecto pasarían por terceros. Decisión aparte.
- [x] **Repo propio** (2026-12-14): `.git` en la carpeta del proyecto, `.gitignore` de Unity, subido a https://github.com/AdrianITT/RunnerDino (rama `main`).
- [ ] Borrar `Assets/_Recovery/0.unity` si ya no se necesita
- [ ] **`Assets/Editor/RunnerSetup.cs` es peligroso**: es el montaje inicial del proyecto
      (menú *RunnerDino > Configurar escena*). Ejecutarlo HOY reharía el catálogo con 3
      obstáculos y desconectaría media escena. Su propio comentario dice que se puede
      borrar. No se borró porque no hay git y sería irreversible: confirmar con el usuario.
- [x] Convertir los `.cs` restantes a UTF-8 (ya están todos en UTF-8/ASCII)

## Pendientes nuevos (2026-11-11)

### Animaciones con prompts de imagen y animación

- [ ] **Escribir los prompts** (imagen fija + prompt de animación para Flow/Veo o similar)
      de las animaciones que faltan. Mismo estilo que los assets (pixel art con aire
      cartoon, fondo magenta para sprites). Candidatas:
      - Muerte por choque y "se la hizo encima" (hoy hay un solo cuadro de muerte).
      - Salto con cuadros de despegue / aire / caída (hoy es un solo sprite deformado).
      - Recoger taco y Dino Pepto (reacción corta).
      - Victoria al llegar al baño (puerta, entrar).
      - Viga cayendo de la grúa y bola de cemento rodando (hoy rotan/caen por código).
- [ ] Ojo con lo aprendido (ver HISTORIAL 2026-11-07): las tiras generadas de golpe
      salieron con el pie trasero idéntico en todos los cuadros. Lo que funcionó fue
      **editar la misma imagen** cuadro por cuadro, o deformar un solo dibujo.
- Relacionado: la tarea vieja "Animaciones (correr, saltar, agacharse, morir) con 2D
  Animation" se cubre con esta; correr y agacharse ya están hechos.

### Video publicitario

- [ ] **Crear un video publicitario** del juego (tráiler corto, vertical u horizontal
      según dónde se publique: tienda, TikTok/Shorts…). Por definir: duración, guion,
      si se graba jugando en el editor/APK o se arma con imágenes y animaciones
      generadas. Las 14 ilustraciones de historia y la intro sirven de material.

### Mejores niveles: nivel en los andamios con subida por grúa (idea sin cerrar)

- [x] **Definir la idea antes de tocar código.** (2026-12-02: decidido que serán los niveles 6 a 10) Lo que se sabe: un nivel que ocurre
      **encima de los andamios**, y en algún punto el dino **sube por una grúa**.
      Encaja con la historia: el 9 es "La grúa" (se lleva el baño) y el 10 es "Piso 20"
      (el baño está arriba, el elevador es una cuerda). Podría ser el nivel 10.
- Preguntas que hay que contestar:
  - ¿Es un nivel normal con otro fondo/suelo (tablones de andamio, cielo, ciudad abajo)
    o tiene mecánica nueva? Lo primero sale casi solo con datos (`NivelData` + arte);
    lo segundo es otro tamaño de trabajo.
  - **¿Cómo se "sube" por la grúa?** Hoy la cámara es fija, el jugador no se mueve en
    X y el suelo está a una altura única: todo el juego es horizontal. Opciones:
    (a) tramo de transición escenificado (cinemática corta, la grúa lo levanta y el
        nivel sigue más arriba con otro fondo) — barato;
    (b) plataformas a varias alturas con huecos que caen al vacío — cambia suelo,
        `IsGrounded`, validador de patrones y la regla "perder = chocar";
    (c) tramo vertical de verdad (trepar el mástil esquivando cosas) — cámara que sigue
        y controles nuevos; es casi otro juego.
  - ¿Caer del andamio mata o solo baja de piso / quita aguante?
  - Obstáculos propios del andamio: tablón suelto, cubeta que cuelga, hueco entre
    módulos, gancho de la grúa que pasa barriendo…
- Recomendación inicial: empezar por (a) + fondo y suelo de andamio, que reutiliza todo
  lo validado, y dejar (b)/(c) para cuando la idea esté clara. Pasar por la skill
  `obstaculo-nuevo` para cada obstáculo nuevo.

### Decisiones del 2026-12-02

- [x] **Prueba en móvil hecha por el usuario: "todo está bien"** (APK 1.2). Cubre control,
      tutorial, agachado sostenido, pausa, tamaño del dino y rendimiento.
- **Los niveles en los andamios serán del 6 al 10** (cinco niveles seguidos). Encajan con
  la historia: 6 La puerta no abre · 7 Por un segundo · 8 Es el del jefe · 9 La grúa ·
  10 Piso 20. El 9 y el 10 piden la subida por la grúa; los 6-8 pueden ser el andamio
  "a ras" y la subida ocurrir hacia el final del 8 o en el 9.
- [x] Con cinco niveles ya no vale solo un cambio de fondo: hace falta **arte de andamio
      (suelo de tablones, fondo con ciudad abajo, nivel de altura creciente)** y al
      menos 2-3 obstáculos propios. Falta decidir el tipo de subida (a/b/c, arriba).
- **Elegida la opción (c): tramo vertical de verdad** (2026-12-02). El dino trepa el
  mástil de la grúa esquivando cosas que caen. Es un modo de juego nuevo, no un fondo.
- Borrador de diseño (sin validar, pendiente de respuesta del usuario):
  - Vista: la cámara sube con el dino; el mástil ocupa el centro con **2 o 3 carriles**.
  - Control: **deslizar izquierda/derecha = cambiar de carril**, tocar = impulso/agarre
    rápido (a decidir). Se mantiene la regla "un gesto, una cosa".
  - Peligros que caen desde arriba: vigas, cubetas, ganchos que barren, tacos podridos.
    Los tramos serían `PatronData` en carriles, validados como los de suelo.
  - El aguante sigue bajando; la meta es llegar arriba (el baño del piso 20 en el nivel 10).
  - Dónde: el tramo vertical es una **sección** dentro del nivel (final del 8, mitad del 9,
    nivel 10 casi entero), no los cinco niveles; el resto es andamio horizontal.
  - Código nuevo: controlador de carriles, spawner vertical, cámara que sube, validador
    de carriles (no reutiliza el del salto de 0.748 s). Es la tarea más grande del proyecto.
- Respuestas del usuario (2026-12-02): **3 carriles**, **tocar = impulso**, y **primero un
  solo nivel de prueba** antes de montar los niveles 6-10.
- [x] **Prototipo de escalada** (2026-12-02): escena `Escalada` + `Escalada.cs`, botón
      ESCALADA en el menú. Ver HISTORIAL.
- [x] ~~DESCARTADO (vertical)~~ **⭐ Probar la escalada en el móvil** (APK 1.3 compilada 2026-12-02): ¿se lee bien
      el deslizar lateral? ¿el impulso sirve para algo? ¿es muy fácil/difícil?
- [x] ~~DESCARTADO (vertical)~~ Ajustar con lo que diga el usuario. Sospechas: el aguante sobra (bot llegó con 74 %),
      y el impulso no tiene motivo para usarse aparte de ganar tiempo.
- [x] ~~DESCARTADO (vertical)~~ Arte de la escalada: dino trepando (de espaldas o de lado, 2-4 cuadros), mástil de
      grúa de verdad, cubetas/herramientas que caen. Hoy usa Dino_Idle, Bloque y Bola.
- [x] ~~DESCARTADO (vertical)~~ Al pasar a los niveles reales: quitar el botón ESCALADA del menú y meter el tramo
      dentro de los niveles 8-10 (decidir cómo se entra y se sale del modo vertical).
- **CAMBIO (2026-12-02, mismo día):** el usuario probó/vio el prototipo y **no le gusta;
  vuelve a la opción (a): escena corta.** La grúa sube al dino en una cinemática breve y
  el nivel sigue más arriba con otro fondo. El tramo vertical de 3 carriles queda
  **descartado** (no volver a proponerlo). Su prueba completa sí pasó (ver HISTORIAL).
- [x] Prototipo vertical **borrado** (2026-12-02, con permiso del usuario): `Escalada.cs`,
      escena `Escalada`, botón del menú y entrada del build. Sigue dentro de la APK 1.3.
- [x] **Plan (a), confirmado (2026-12-02):** 6-8 andamio cada vez más alto (suelo de tablones,
      fondo con la ciudad abajo); en el 9 la grúa engancha al dino a media carrera
      (≈3 s, sin control, el mundo se para) y el nivel sigue arriba; el 10 entero arriba.
      Técnicamente es poco: fondo/suelo por nivel en `NivelData` + una cinemática.
      El cuello de botella es el arte.
- [x] Prompts de arte escritos en `PROMPTS_ANDAMIOS.md` (2026-12-02): suelo de tablones,
      fondo medio, fondo alto, gancho, dino colgado y 3 obstáculos opcionales.
- [x] **Arte generado por el usuario** (2026-12-02, carpeta `Assets/Art/dic 02 - 20_53`).
- [x] **Arte montado** (2026-12-02): suelo de andamio, fondo medio (6-9), fondo alto (tras
      la grúa y 10), gancho y dino colgado. Ver HISTORIAL.
- [x] **Obstáculos de andamio** (2026-12-02): el usuario eligió tablón y lona amarillos.
      Hechos como **sustituciones** en los niveles 6-10 (mismo collider, otro dibujo):
      Bloque → bote de pintura · Montículo → tablón suelto · Viga → lona. Ver HISTORIAL.
- [x] **Dino señalando** → guía del tutorial del nivel 1 (el usuario dejó el uso a
      criterio de Claude). Junto al cartel, señalando hacia el obstáculo que viene.
- [ ] ⭐ Ver en el móvil el bote, el tablón y la lona corriendo, y el guía del tutorial.
- [ ] Los niveles 6, 7 y 8 se ven iguales (mismo fondo medio). Si se quiere escalada
      visual entre ellos, hace falta otro fondo o tintes por nivel.
- [ ] El fondo se sigue espejando (Parallax), así que el fondo medio sale simétrico.
- [x] **Código con arte provisional** (2026-12-02): `Escenario.cs` + campos de escenario y
      grúa en `NivelData`. Niveles 6-10 con suelo color madera y la ciudad más abajo cada
      vez; grúa en el 9 a los 275 m. Ver HISTORIAL.
- [ ] **⭐ Probar los niveles 6-10 y la grúa jugando** (hace falta APK 1.4 o el editor).
- [x] Al llegar el arte: poner `piso`, `fondo`, `fondoTrasGrua` en los niveles 6-10 y
      cambiar el gancho de rectángulos por el sprite (`Escenario.CrearGancho`) y el dino
      por el sprite "colgado". **Ojo:** un suelo nuevo debe medir lo mismo de tramo que el
      actual (`GroundScroller.anchoTramo` = 4.966) y un fondo nuevo en caliente debe tener
      el mismo ancho que el anterior (`Parallax.Cambiar` no recalcula copias).
