# Números de balance de RunnerDino

Todo cuelga de un dato: **cuánto dura una carrera perfecta**. Si cambias velocidad o
`goalDistance`, recalcula esto antes de tocar cualquier otro número.

## La carrera perfecta

Con los valores de hoy (`initialSpeed` 6, `maxSpeed` 11, `speedIncreaseRate` 1 s
subiendo 0.2, `goalDistance` 400):

- Llega a 11 m/s a los 25 s, habiendo recorrido **210 m**
  (suma de 6+0.2k para k=0..24)
- Los **190 m** restantes a 11 m/s → **17.3 s**
- **Total ≈ 42 s**

Medido en ejecución: **43.0 s**. La fórmula sirve para planear.

## Aguante

| | valor | por qué |
|---|---|---|
| Máximo | 100 | |
| Bajada | 1.4 / s | 71 s de barra |
| Taco | −10 | convierte el acelerón gratis en apuesta |
| Dino Pepto | +30 | con dos tacos encima necesitas uno |

**Calibra contra la carrera CON obstáculos, no sin ellos.** Los primeros números
(bajada 2.0, taco −15) salieron de una carrera vacía de 43 s y parecían correctos:
sobraban 13. Pero en la partida real los charcos frenan y los tacos cobran, y un bot
que **esquivó absolutamente todo** perdió por barra en el metro 338 de 400. Una pista
vacía es ~43 s; una con obstáculos se acerca a los 50.

**No ligues la barra a la velocidad.** Como la meta es por distancia y la barra baja
por tiempo, ir lento ya cuesta aguante por geometría del nivel. Una resta por frame.

## Velocidad

`ObstacleSpawner.Speed` es la velocidad final del mundo, ya con el modificador:
`Speed = baseSpeed * SpeedFactor`. El suelo y los obstáculos la leen, así que cambiarla
mueve el mundo entero sin tocar nada más.

- Charco de cemento: ×0.6 por 1.5 s
- Piso mojado: ×1.4 por 2 s
- Taco: ×1.35 por 2.5 s
- Bola de cemento: rueda a `Speed × 1.5` (más rápido que el mundo, a propósito)

## Salto

- `jumpForce` 11, `gravityScale` 3 → sube **1.95 u** (medido), suficiente para todo
  lo que está en el suelo
- `jumpBufferTime` 0.12 s y `coyoteTime` 0.10 s: no los bajes sin probar. Existen
  porque `IsGrounded()` parpadea (el suelo se mueve cada frame) y porque `StandUp()`
  teletransporta al jugador 0.22 u hacia arriba.

## La trampa de los `static`

`ObstacleSpawner.Speed`, `SpeedFactor` y todo `Aguante` son `static`, y **los static
sobreviven a recargar la escena**. Si agregas uno, reséalo en `Start()` o el jugador
reinicia con el estado de la partida anterior. Ya mordió tres veces.
