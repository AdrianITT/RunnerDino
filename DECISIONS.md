# Decisiones — campaña de niveles

Qué se eligió, qué se descartó y por qué. Lo que se descartó importa tanto como lo
elegido: es donde se ve la solución que casi tomamos.

---

## D1 — Un nivel es un archivo de datos, no una escena

**Elegido:** `NivelData` (ScriptableObject) por nivel. Una sola escena de Unity que
carga el nivel activo.

**Descartado — una escena por nivel.** Es lo primero que uno piensa y lo peor que
escala: 15 copias de la misma configuración de cámara, suelo, canvas y spawner. Cambiar
el HUD obligaría a tocar 15 escenas, y ya hemos visto en este proyecto que lo que se
repite a mano se desincroniza (pasó con los `static` tres veces).

**Descartado — un JSON.** Unity ya tiene ScriptableObject, que da editor visual,
referencias a prefabs sin resolver rutas y validación en compilación. Meter JSON sería
reinventarlo peor.

---

## D2 — El roster es "qué prefabs puede usar este nivel", no una redefinición

**Elegido:** el catálogo de los 11 tipos (con su `spawnY`, `allowGroups`, `minDistance`)
sigue viviendo en el spawner, porque esas alturas salen de la geometría de la escena y
son iguales en todos los niveles. `NivelData.roster` solo dice **cuáles se habilitan**.

**Regla:** roster vacío = todos habilitados. Así el Nivel 1 se comporta exactamente
como el juego de hoy sin configurar nada, y el paso 1 es verificable contra la
calibración existente.

**Descartado — que cada nivel redefina las alturas.** Multiplicaría por 15 el riesgo de
que un obstáculo quede imposible o gratis, que es el bug más caro que hemos tenido
(el andamio con la pata, la viga mal puesta).

---

## D3 — Patrones compatibles por composición, no listados por nivel

**Elegido (paso 2):** cada `PatronData` declara qué prefabs usa. Un nivel puede usar un
patrón si **todos** sus prefabs están en el roster del nivel.

**Por qué:** añadir un patrón nuevo lo hace disponible automáticamente en todos los
niveles que lo soporten. Con 15 niveles, listar patrones a mano en cada uno serían 15
listas que mantener.

**Descartado — que cada nivel liste sus patrones.** Control total, pero el coste de
añadir un patrón crece con el número de niveles. Exactamente lo que queremos evitar.

---

## D4 — El aguante por nivel será un multiplicador, no un número absoluto

**Elegido (paso 7):** `NivelData.aguanteMultiplicador` sobre una base global.

**Por qué:** el usuario eligió calibrar el aguante *después* de tener los niveles. Con
números absolutos eso significa reeditar 15 archivos. Con multiplicador, "subir la
dificultad general" es cambiar la base una vez y los 15 se mueven juntos, conservando
sus diferencias relativas.

**No se implementa todavía:** sería un campo sin usar. Se añade en el paso 7.

---

## D5 — Dificultad por composición y ritmo, no solo por velocidad

**Pendiente de decidir al producir los niveles.** La curva de velocidad actual (6→11 en
25 s) se recorre entera en ~40 s, así que **todos los niveles la recorren igual**. Si la
única palanca fuera la velocidad, el nivel 14 se sentiría como el 2.

Las palancas reales, por orden de efecto: **ritmo** (intervalo entre spawns) > **roster**
(qué verbos exige) > **patrones** (combinaciones que obligan a encadenar salto/agache) >
velocidad.

---

## D6 — No se crea un tablero kanban aparte

**Elegido:** `TAREAS.md` + `HISTORIAL.md` siguen siendo la memoria del proyecto, con la
skill `bitacora` obligando a leerlos al empezar y escribirlos al terminar.

**Descartado — un kanban nuevo en paralelo.** Partiría la memoria del proyecto en dos
sitios que se contradirían. Este repo no tiene commits (la raíz de git es `D:\`), así
que esos dos archivos son la *única* memoria entre sesiones; duplicarla es el riesgo,
no la solución.


---

## D7 — Los patrones dejan de ser una preferencia y pasan a ser necesarios

**Medido el 2026-11-02, tres partidas seguidas del bot** (que esquiva casi perfecto,
~950 saltos en 40 s):

| Partida | Resultado | Distancia | Tiempo |
|---|---|---|---|
| 1 | murió | 382/400 m | 37.7 s (aguante a 0) |
| 2 | **GANÓ** | 400/400 m | 42.9 s |
| 3 | murió | 41/400 m | 5.4 s |

**Una victoria de tres, para un jugador casi perfecto.** Y una muerte a los 41 m, en los
primeros 5 segundos, cuando solo están habilitados bloque, arena y triplay.

Esto deja de ser una advertencia teórica: el generador aleatorio **ya está produciendo
combinaciones que nadie puede pasar**. Es exactamente el riesgo que describía la opción
(a) de la decisión de estructura, ahora con números.

Consecuencia: el paso 2 (patrones) no es una mejora de calidad, es lo que hace que el
juego sea jugable. Sube de prioridad.

---

## D8 — Corrección: el aguante no es "flojo", es de varianza alta

Dos mediciones anteriores decían que la barra nunca bajaba de 47-56 y concluí que 1.4/s
estaba flojo. Con más muestras eso resultó incompleto: en la partida 1 de arriba la barra
llegó a **0** a los 37.7 s y mató al jugador a 18 metros de la meta.

La diferencia la hacen los tacos (−10 cada uno) y los charcos, que salen al azar. O sea
que **el aguante no está mal calibrado: está sin controlar**, porque depende de cuántos
recogibles y frenos te toquen. Arreglarlo tocando solo el número de bajada no va a
funcionar; hace falta controlar la composición, que es otra vez el paso 2.

No cambiar 1.4/s todavía. Primero patrones, luego recalibrar sobre algo estable.

---

## D9 — El espaciado se mide contra el vuelo del salto, no contra el tiempo de reacción

**Elegido:** la separación mínima entre dos obstáculos se calcula desde el **vuelo del
salto medido** (0.748 s con `jumpForce 11` y `gravityScale 3`), no desde un tiempo de
reacción inventado.

Reglas, en segundos entre la *llegada* de A y la de B, a `velocidadMaxima`:

| A → B | mínimo | de dónde sale |
|---|---|---|
| saltar → saltar | 0.80 s | vuelo 0.748 + margen: hay que aterrizar antes de volver a saltar |
| saltar → agachar | 0.60 s | aterrizar (0.53 s) + agacharse |
| agachar → saltar | ancho de A + 0.35 s | el reloj corre desde la **salida** del techo |
| agachar → agachar | ancho de A + 0.15 s | se puede seguir agachado |
| cualquiera → recogible | 0 s | un recogible puede ir **dentro** de un obstáculo (es el diseño del Pepto bajo la viga) |

Si B es `BolaCemento` la velocidad relativa es 1.5×.

**Descartado — "0.45 s de tiempo de reacción".** Es lo que tenía el primer validador y
daba los 15 tramos por buenos. Pero describe cuánto tarda el jugador en *decidir*, no
cuánto tarda el dino en *volver al suelo*. Con esa regla dos bloques quedaban a 0.64 s y
el dino aterrizaba encima del segundo: el bot murió así 5 de 5 veces, siempre con la misma
firma (`suelo=False`, a media altura, contra un `Bloque`).

**Consecuencia:** el espaciado es un cálculo, no un gusto. Si algún día cambia `jumpForce`
o `gravityScale`, los 15 tramos quedan mal **en silencio**. De ahí la tarea de dejar el
validador en `Assets/Editor/` en vez de en un comando de usar y tirar.

---

## D10 — Un fallo del bot se parece exactamente a un fallo del juego

Tres veces en esta sesión una medición "probó" algo falso:

1. La cordura medía el salto en 40 frames → 0.92 u en vez de 1.95 → cinco muertes que
   habría dado por reales.
2. El bot se levantaba estando ya **debajo** del triplay, porque decidía mirando el
   obstáculo "siguiente" y el triplay deja de serlo en cuanto entras 0.3 m. Parecía un
   obstáculo imposible.
3. El reinicio esperaba un retardo fijo en vez de esperar al jugador **nuevo**, así que la
   partida 2 de cada tanda arrancaba sobre el jugador muerto y salía "0.0 s, 0 saltos".

**Regla:** la cordura de la skill `verify` (tres saltos de ~1.95 u) no es burocracia, es lo
único que separa una medición de una invención. Y la autopsia de la muerte (qué mató, a qué
dx, en qué estado iba el dino) es lo que distingue "no tuvo tiempo" de "tuvo tiempo y no
actuó". Sin esos dos datos los números del bot no valen nada.

---

## D11 — El `offsetX` de un patrón es tiempo de llegada, no posición

**Elegido:** el spawner coloca cada entrada de un patrón resolviendo

    x = jugadorX + factor * (spawnPositionX + offsetX - jugadorX)

donde `factor` es cuánto más rápido que el mundo viaja ese obstáculo (1 para todo
menos la bola de cemento, que es 1.5).

**Por qué:** con colocación por posición, la bola **adelantaba** a lo que tenía delante
en el mismo patrón. Medido en "Cierre duro": triplay a 2.18 s, bola a 2.06 s, pese a
estar la bola 10 m más atrás. El jugador se encontraba los dos a la vez.

**Descartado — sacar la bola de los patrones y dejarla suelta.** Más simple, pero la
bola es justo el obstáculo que gana con contexto (viene detrás de algo y te obliga a
salir rápido). Y el problema reaparecería con cualquier obstáculo futuro que no vaya a
la velocidad del mundo.

**Descartado — compensar en el validador.** Es lo que hacía: convertía a tiempo usando
1.5× para la bola. Daba los tramos por buenos porque medía la holgura *correctamente*
en un mundo donde la colocación era *incorrecta*. Arreglar la colocación hace que el
validador se simplifique: ahora todo convierte a tiempo con la misma velocidad.

**Consecuencia buena:** `offsetX` pasa a significar lo mismo para todos los obstáculos
("cuánto después del inicio del tramo me llega esto"), que es lo que ya suponían las
reglas de D9. El largo del tramo también se mide así: el ancho de lo que va rápido
cuenta dividido por su factor, porque ocupa menos tiempo.

---

## D12 — El ritmo es del nivel, no del spawner

**Elegido:** `NivelData.respiroMin/Max` (la pausa entre tramos) y el spawner lo aplica al
arrancar.

**Por qué:** D5 dijo que la palanca de dificultad más fuerte es el ritmo. Pero desde que
entraron los tramos, los campos de ritmo del nivel (`intervaloMin/Max`, `probGrupo`,
`separacionGrupo`) no hacían nada: el ritmo real era un respiro global del spawner. Los 15
niveles habrían tenido todos el mismo ritmo y se habrían diferenciado solo por largo y
roster. Se detectó al planificar los niveles, no por un bug visible.

**Límite inferior:** el respiro no puede bajar del vuelo del salto + margen (D9). El
validador lo comprueba nivel por nivel.

---

## D13 — Ganar enseña la historia en vez del cartel de victoria

**Elegido:** al ganar sale directamente la pantalla de historia, que incluye el
resultado (tiempo, estrellas, récord) y los botones Otra vez / Niveles / Siguiente.

**Descartado — cartel de victoria y después la historia.** Es lo más obvio, pero son dos
pantallas y un toque de más entre cada nivel. En un runner lo que se quiere es volver a
correr cuanto antes.

**Perder no cambia:** sigue el cartel de final con Otra vez / Niveles. La historia es el
premio de ganar.

---

## D14 — Rescate de Pepto: con la barra baja, el generador da una oportunidad

**Elegido:** si la barra de aguante está por debajo del 15% (`ObstacleSpawner.umbralRescate`),
el siguiente tramo se elige entre los que traen un Pepto, si hay alguno disponible.

**Por qué:** el simulador mostró que sin esto la barra era una lotería. El jugador medio
llegaba sobrado casi siempre, pero un 6-14% de partidas se perdía por mala suerte (pocos
tramos con Pepto), e incluso el jugador perfecto perdía un 1%. Perder sin haber hecho nada
mal es lo peor que le puede pasar a un runner.

**El rescate da la oportunidad, no la victoria:** el Pepto sigue habiendo que cogerlo, y
los tacos siguen restando. Con el umbral en 0.15, el jugador medio pierde del 2% al 15%
según el nivel y el perfecto, 0%.

**Descartado — bajar la bajada de la barra.** Probado: a cualquier valor, o se pierde por
suerte o la barra deja de importar. El problema era la varianza, no el nivel medio.

**Descartado — umbral alto (0.35).** La barra se quedaba oscilando en la mitad y daba igual.

**Para quitarlo:** `umbralRescate = 0` en el spawner. Hay que recalibrar después con
*RunnerDino > Calibrar aguante*.

---

## D15 — Lo que acelera cuenta al espaciar

**Elegido:** las zonas que aceleran el mundo (piso mojado x1.4, taco x1.35) se tienen en
cuenta en los dos sitios donde se espacian obstáculos: el validador mide los pares que
llegan mientras dura el efecto a la velocidad acelerada, y el spawner alarga el respiro
del tramo siguiente por el mayor factor de aceleración del tramo.

**Por qué:** D9 dice que entre dos saltos tiene que caber un vuelo entero, en SEGUNDOS. A
x1.4, los mismos metros duran un 30% menos: «Mojado y dos» dejaba 0.57 s entre bloques con
un salto de 0.75 s. El taco cuenta aunque se pueda esquivar: comérselo ya castiga (barra y
velocidad), no puede además dejar un tramo imposible.

**Descartado — quitar la aceleración.** Es la mecánica: ir rápido acerca el baño pero
complica esquivar. Lo que había que arreglar era el espaciado, no la idea.

---

## D16 — Modo infinito: sin barra y sin pasar de 11 m/s

**Elegido:** el infinito es el clásico puro. No hay barra de aguante (multiplicador 0, sin
Pepto en el roster) y la puntuación es la distancia. La dificultad sube con los metros
(rango de tramos y respiro, en 1500 m), pero la velocidad máxima se queda en 11 m/s.

**Por qué sin barra:** el pedido era «como el dino del navegador», y la barra con rescate
está calibrada para partidas de distancia fija. En una partida sin final, la barra solo
añade una segunda forma de perder que no depende de esquivar.

**Por qué no más rápido:** el validador espacia todos los tramos para la velocidad máxima
de peor caso. Subirla en el infinito obligaría a separar todos los tramos (también los de
la campaña) o dejaría de garantizar que se pueden pasar.

**Para revisar jugando:** si se echa de menos la barra, se puede dar como opción del modo.

---

## D17 — Estrellas: llegar, RÁPIDO y AGUANTE

**Elegido (por el usuario):** tres estrellas independientes, cada una un logro con nombre:
llegar al baño, llegar RÁPIDO (tiempo) y llegar con AGUANTE (barra al tocar el baño). Los
dos listones los calcula el simulador por nivel (*RunnerDino > Calibrar estrellas*).

**Por qué:** solo por tiempo no se podían repartir. El reloj solo lo mueven el charco y el
piso mojado; en los niveles 1-2 no hay ninguno y todos tardaban lo mismo, y en otros 3★ y
2★ quedaban casi en el mismo listón. La barra mide lo otro que el jugador hace bien o mal:
esquivar los tacos y coger el Pepto.

**Consecuencia aceptada:** en los niveles 1-2 (sin zonas ni recogibles) llegar ya da las
tres. Son niveles de aprendizaje: no hay otra cosa que hacer bien.

**Descartado:** (b) quitar las estrellas en los niveles sin zonas, (c) dejarlo como estaba.
