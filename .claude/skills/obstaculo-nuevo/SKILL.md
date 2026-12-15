---
name: obstaculo-nuevo
description: >
  Receta completa para agregar un obstáculo, recogible o zona al runner RunnerDino:
  crear el prefab, calcular su altura, conectarlo al spawner y verificar que de verdad
  se puede esquivar. Úsala SIEMPRE que se hable de agregar, cambiar o calibrar un
  obstáculo, un recogible, una zona de velocidad, una trampa o un "power-up" del juego
  (bloque, viga, andamio, zanja, taco, Dino Pepto, bola de cemento, charco...), aunque
  el usuario no diga la palabra "obstáculo" y aunque parezca un cambio de un solo valor.
  También cuando algo "no se puede esquivar" o "no se puede pasar".
---

# Agregar un obstáculo a RunnerDino

El juego ya tiene 11 tipos hechos con esta misma receta. Los dos bugs más caros del
proyecto salieron de saltarse pasos de aquí, así que vale la pena seguirla entera.

## Antes de tocar nada: ¿a qué verbo responde?

El jugador solo sabe hacer dos cosas: **saltar** y **agacharse**. Todo obstáculo nuevo
tiene que mapear limpio a una de las dos, o a una decisión de "lo agarro o no".
Si no sabes decir con qué se esquiva, todavía no está diseñado.

Las cuatro familias que ya existen:

| Familia | Cómo se resuelve | Tag | Ejemplos |
|---|---|---|---|
| Suelo | saltar | `Obstacle` | Bloque, MonticuloArena, Zanja |
| Elevado | agacharse | `Obstacle` | Triplay, Viga, AndamioBajo |
| Zona | se pisa, no mata | `Untagged` | CharcoCemento, PisoMojado |
| Recogible | se agarra, no mata | `Untagged` | TacoExtra, DinoPepto |

**El tag decide si mata.** `PlayerController.OnTriggerEnter2D` solo muere con tag
`Obstacle`. Una zona o recogible con ese tag mata al jugador: es el error más fácil.

## Alturas: calcúlalas, no las inventes

Léelas de la escena en vez de escribir constantes. Cambian si alguien mueve el suelo:

```csharp
float groundTop = GameObject.Find("Ground").GetComponent<Collider2D>().bounds.max.y;
float playerH   = player.GetComponent<Collider2D>().bounds.size.y;
float crouchTop = groundTop + playerH * 0.5f;   // cabeza estando agachado
```

- **Suelo**: `spawnY = groundTop + alto/2` (apoyado).
- **Elevado**: la parte BAJA tiene que quedar ~0.12 por encima de `crouchTop`, y por
  debajo de `groundTop + playerH` para que de pie sí choque. Si no cumple las dos,
  o es imposible o es gratis.
- **Compuesto** (varios hijos): raíz con `spawnY = 0` y las alturas en los hijos, en
  coordenadas de mundo. Así lo hacen `Viga` y `AndamioBajo`.

## Que no bloquee el paso

El `AndamioBajo` nació con una pata con collider en la entrada del túnel: no se podía
pasar ni agachado ni saltando. **Las patas, montantes y adornos van sin `Collider2D`.**
Antes de darlo por bueno, lista los colliders que quedaron y pregúntate por cada uno
si es el que quieres que mate.

## Receta

1. **Prefab**: copia `Assets/Prefabs/Obstacle.prefab` (ya trae Rigidbody2D cinemático,
   `ObstacleMovement` y collider). Ajusta nombre, tag, escala, color, `isTrigger = true`.
2. **Comportamiento**, si lo necesita: `SpeedZone` para zonas y recogibles
   (velocidad y/o aguante, ver `references/balance.md`), o un script propio para algo
   que se mueva distinto (`RollingBall`, `HangingBeam`).
3. **Al spawner** (`ObstaclesContainer`), con `SerializedObject`: `prefab`, `spawnY`,
   `allowGroups` y `minDistance`.
4. **`minDistance`** siempre. Es desde qué metro puede salir. Sin esto el tipo nuevo
   aparece en el segundo 0 y abruma. Lo que hay hoy: básicos 0 · cemento/mojado 40 ·
   zanja 60 · taco 80 · viga 100 · Dino Pepto 120 · andamio 150 · bola 250.
5. **Verifica la geometría** antes de cantar victoria: instancia el prefab junto al
   jugador y comprueba numéricamente que las cajas solapan como esperas.
6. **Pruébalo corriendo** con la skill `verify`. Que compile no dice nada sobre si se
   puede esquivar.
7. **Apúntalo** en `TAREAS.md` y `HISTORIAL.md` (skill `bitacora`).

## Cuántos caben

El spawner elige **al azar uniforme** entre los tipos habilitados, así que cada tipo
nuevo diluye a los demás. Hoy son 11, por encima del tope de ~8 que nos pusimos; se
sostiene solo porque `minDistance` hace que nunca estén todos activos a la vez.
Antes de meter el número 12, pregunta si no conviene quitar uno.

## Si algo "no se puede esquivar"

Casi nunca es el obstáculo. El orden que ha funcionado:

1. ¿Puede saltar? Mide `IsGrounded()` y la altura real en ejecución, no de memoria.
2. ¿El collider que mata está donde crees? Lista los colliders del prefab.
3. ¿Las alturas dejan hueco? Compara las cajas con números.

Dos veces el síntoma fue "el obstáculo X no se puede pasar" y la causa estaba en
`PlayerController`, no en el obstáculo.
