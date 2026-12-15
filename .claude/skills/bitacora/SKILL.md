---
name: bitacora
description: >
  La convención de bitácora de RunnerDino: TAREAS.md para lo que falta y HISTORIAL.md
  para lo que cambió y POR QUÉ. Úsala al terminar cualquier cambio en el proyecto
  (código, prefabs, escena, balance, bugs arreglados o decisiones de diseño tomadas),
  y también al empezar una sesión para saber en qué va el proyecto. Si el usuario dice
  "lee los .md", "apúntalo", "qué falta", "en qué íbamos" o pide un plan, esta skill
  dice dónde va cada cosa y con qué formato.
---

# Bitácora de RunnerDino

Dos archivos en la raíz, y la diferencia importa:

- **`TAREAS.md`** — lo que falta y lo que se decidió. Mira al futuro.
- **`HISTORIAL.md`** — lo que cambió y por qué. Mira al pasado, lo más reciente arriba.

Este proyecto no tiene commits (el repo git tiene la raíz en `D:\`, el disco entero),
así que **estos dos archivos son la única memoria que hay**. Si algo no se apunta, se
pierde entre sesiones.

## Qué va en cada uno

`TAREAS.md` usa `[ ]` pendiente · `[~]` en progreso · `[x]` hecho. Al cerrar una tarea
se marca, no se borra: la lista de lo hecho es la que explica por qué el código está
como está.

En `HISTORIAL.md`, cada entrada lleva fecha y título, y responde **qué cambió y por qué**.
El "por qué" es el valor real: en tres semanas el "qué" se lee en el código, pero la
razón no. Compara:

- Flojo: "Quitado el contador `ceilingCount`."
- Útil: "Quitado el contador `ceilingCount`: sumaba al entrar y restaba al salir, alguna
  salida no se disparaba y el salto quedaba muerto toda la partida. Ahora se consulta
  en el momento con `Physics2D.OverlapBox`, que no se puede desincronizar."

## Lo que de verdad vale la pena apuntar

- **Bugs con su causa raíz**, no solo el síntoma. Tres de los bugs de este proyecto se
  diagnosticaron mal la primera vez; el historial es lo que evitó repetir el error.
- **Decisiones de diseño y las alternativas descartadas.** Hay una sección de ideas
  descartadas a propósito, para no volver a proponerlas como si fueran nuevas.
- **Números y de dónde salen.** "Bajada 2/s" no dice nada; "2/s porque la carrera
  perfecta dura 42 s y la barra da 50 s" sí.
- **Trampas de la herramienta**, cuando cuestan tiempo (Unity sin foco no compila).

No apuntes lo que el código ya dice solo, ni detalles que solo importan dentro de la
conversación de hoy.

## Cuándo escribir

Al terminar el cambio, no al empezarlo: hasta que algo está probado no sabes qué pasó
de verdad. Si una sesión descubre que un diagnóstico anterior estaba mal, **corrige la
entrada vieja o escribe una nueva que lo diga**; dejar el diagnóstico equivocado en pie
es peor que no haber apuntado nada.

## Al empezar una sesión

Lee los dos antes de proponer nada. `TAREAS.md` dice qué falta y qué ya se decidió, y
`HISTORIAL.md` dice qué se intentó y qué no funcionó. Varias veces el usuario ha pedido
explícitamente "recuerda leer los .md": dalo por hecho siempre.
