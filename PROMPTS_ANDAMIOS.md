# Prompts de arte — niveles de andamios (6-10)

Para Google Flow, igual que el resto del arte. En inglés porque así obedece mejor.
Reglas aprendidas (ver HISTORIAL):

- **Sprites sueltos → fondo magenta liso (#FF00FF)**, para recortarlos en Unity.
- **Fondos y suelos → que se repitan sin espejar** ("seamless horizontally tileable").
  El fondo actual se espeja y por eso salen dos grúas gemelas: no repetirlo.
- Para el dino, **adjunta la imagen del dino actual como referencia** (`Dino_Idle.png`)
  y pide que sea el mismo personaje. Las IA no mantienen al personaje si no lo ven.
- Nada de texto ni marcas de agua dentro de la imagen.

Bloque de estilo que va al final de todos:

> Pixel art game asset with a cartoon feel, bold dark brown outline, flat two-tone
> shading, warm construction-site palette (safety yellow, orange, concrete grey, wood
> brown), crisp pixels, no text, no watermark.

---

## 1. Suelo de andamio (niveles 6-10) — el más importante

Sustituye al piso de obra. Se repite en horizontal por donde corre el dino.

```
Side view of a construction scaffolding walkway for a 2D side-scrolling game floor:
a row of worn wooden planks lying on top of yellow metal scaffold tubes, with vertical
poles and diagonal cross-braces going down below the planks, a few nails and paint
splashes on the wood. The top edge of the planks must be perfectly straight and flat
(the character runs on it). Wide horizontal strip, about 6:1 aspect ratio,
seamless horizontally tileable (left and right edges match exactly), no perspective,
straight orthographic side view. Below the structure, solid flat magenta background
(#FF00FF). [BLOQUE DE ESTILO]
```

## 2. Fondo a media altura (niveles 6-8)

Desde el andamio se ven tejados y la ciudad un poco por debajo.

```
Wide 2D game background, side view from a scaffolding several floors up: city rooftops,
water tanks and half-built buildings in the lower half, a couple of distant construction
cranes, warm afternoon sky with soft clouds in the upper half. Calm and not too detailed
so the foreground reads clearly, slightly desaturated. 16:9, seamless horizontally
tileable (left and right edges match exactly; do NOT place any tall unique landmark near
the edges). [BLOQUE DE ESTILO]
```

## 3. Fondo en lo alto (después de la grúa: final del 9 y todo el 10)

Muy arriba: la ciudad pequeña abajo, nubes cerca.

```
Wide 2D game background, very high up, side view: the city is tiny far below at the
bottom edge, rooftops seen from above, clouds at eye level drifting past, top of a
skyscraper under construction, a bright high-altitude sky with a few birds. Gives a
feeling of dizzying height. Calm, slightly desaturated. 16:9, seamless horizontally
tileable (left and right edges match exactly). [BLOQUE DE ESTILO]
```

## 4. Gancho de la grúa (sprite)

```
A big yellow-and-black striped construction crane hook block with a heavy steel hook,
hanging from a thick steel cable that goes straight up out of the frame. Front side view,
centered, game sprite, solid flat magenta background (#FF00FF). [BLOQUE DE ESTILO]
```

## 5. Dino colgado del gancho (sprite, con la imagen del dino adjunta)

```
Use the attached character as reference: same green dinosaur construction worker, same
yellow hard hat and orange safety vest, same proportions and colors. He is hanging from
a crane hook: the hook is caught in the back of his safety vest, he dangles in the air,
legs kicking, arms flailing, panicked face with sweat drops, still clutching his belly
because he needs the bathroom. The cable goes straight up out of the frame. Side view,
centered, game sprite, solid flat magenta background (#FF00FF). [BLOQUE DE ESTILO]
```

## 6. Obstáculos propios del andamio (opcionales, 2-3)

Mismo tamaño y vista que los obstáculos actuales; cada uno por separado sobre magenta.

```
a) A tipped-over paint bucket with a puddle of spilled white paint, side view, small and
   low (the player jumps over it). Game sprite, solid flat magenta background (#FF00FF).
b) A loose wooden plank sticking up at an angle from the scaffolding floor, side view
   (the player jumps over it). Game sprite, solid flat magenta background (#FF00FF).
c) A canvas tarp hanging from a rope at head height, slightly torn, side view (the player
   ducks under it). Game sprite, solid flat magenta background (#FF00FF).
[BLOQUE DE ESTILO]
```

---

**Orden recomendado:** 1 → 2 → 4 y 5 → 3 → 6. Con el suelo y el fondo medio ya se
pueden montar los niveles 6-8; la escena de la grúa necesita el 4 y el 5.
Las imágenes se dejan en cualquier carpeta y se me avisa: yo las recorto y las monto.
