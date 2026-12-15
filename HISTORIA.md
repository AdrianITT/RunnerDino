# Historia — Dino Runner to the Bathroom

**BORRADOR para revisar.** Los remates son una propuesta; el tono lo decide el usuario.
Cada nivel acaba igual: el dino llega al baño… y algo sale mal. La urgencia sube nivel a
nivel, y el 15 tiene que pagar la espera.

Cada remate se muestra en la pantalla de historia **al ganar el nivel**, con una imagen y
una o dos líneas de texto. El título corto es el que va en `NivelData.titulo`.

| # | Título | Remate (texto de pantalla) | Escalada |
|---|---|---|---|
| 1 | Ocupado | Llegas al baño. Está ocupado. Desde dentro se oye un periódico pasar de página. | lo mínimo: mala suerte |
| 2 | Sin papel | Por fin libre… y no queda ni un cuadrito de papel. Hay que buscar otro. | |
| 3 | Fuera de servicio | Un cartel escrito a mano: «NO FUNSIONA». Con faltas y todo. | |
| 4 | La fila | Una fila de doce peones. Todos con la misma cara que tú. | *ya hay imagen: `Historia_Fila`* |
| 5 | Lo están limpiando | El conserje te mira, te señala el piso mojado y niega con la cabeza. | |
| 6 | La puerta no abre | Empujas. Jalas. La puerta estaba pintada… sobre la pared. | absurdo empieza |
| 7 | Por un segundo | Otro peón llega corriendo desde el otro lado. Gana por un casco de ventaja. | |
| 8 | Es el del jefe | Tiene candado de oro y un letrero: «SOLO INGENIERO». | |
| 9 | La grúa | Justo cuando abres la puerta, la grúa levanta el baño entero y se lo lleva. | el baño se mueve |
| 10 | Piso 20 | El único baño libre está en el piso 20. El elevador es una cuerda. | |
| 11 | Inspección | Un inspector con portapapeles está midiendo el baño por dentro. Va para largo. | |
| 12 | Inauguración | Cinta roja, alcalde, banda de música. Nadie entra hasta que corten la cinta. | |
| 13 | Demolición | El baño tiene una X pintada. Detrás, una bola de demolición balanceándose. | peligro real |
| 14 | El último baño | Todos los baños de la obra se fueron en un camión. Solo queda uno… en la otra punta. | todo o nada |
| 15 | ¡Lo lograste! | La puerta se abre. Luz celestial. Coro de ángeles. Los peones aplauden. Alivio. | **el pago** |

## Notas

- El 15 es el único nivel que se gana de verdad: los 14 anteriores son "llegaste, pero…".
  Por eso es más largo y más difícil (decisión del usuario).
- Para las 15 imágenes: mismo estilo que el resto (pixel art con aire cartoon), formato
  escena 16:9, con el dino **actuando** la escena, no en pose neutra.
- Si un remate no gusta, se cambia aquí y en `NivelData.titulo` del nivel; el código no
  depende del texto.
