---
name: verify
description: >
  Cómo conducir RunnerDino CORRIENDO (play mode) para comprobar un cambio con
  observación real: inyectar teclas, medir lo que pasa y leer los internos del jugador.
  Úsala SIEMPRE que haya que confirmar que algo funciona de verdad — que un obstáculo
  se esquiva, que el salto responde, que la barra baja, que se gana o se pierde — y
  cuando el usuario diga "pruébalo", "verifica", "no funciona" o "no me deja".
  Que compile no prueba nada. Para CAMBIAR la escena o los prefabs, usa `unity-mcp`.
---

# Verificar RunnerDino en ejecución

La superficie es el juego corriendo en play mode, manejado con `Unity_RunCommand`,
`Unity_GetConsoleLogs` y `Unity_SceneView_Capture2DScene`. No hay tests ni build
automatizado; no los busques.

Las trampas del editor (foco, recarga de dominio, namespaces, guardar) están en la
skill `unity-mcp`. **Léela antes**, porque sin foco el juego no avanza frames y
cualquier medición da basura.

## El arnés

Un `MonoBehaviour` temporal que se crea solo con `[RuntimeInitializeOnLoadMethod]`
conduce el juego. Protégelo para que solo arranque en las pruebas:

```csharp
[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
static void Boot()
{
    if (GameObject.Find("__TEMPLATES") == null) return;   // solo en pruebas
    Application.runInBackground = true;
    var go = new GameObject("__AUTOPILOT");
    DontDestroyOnLoad(go);
    go.AddComponent<VerifyAutoPilot>();
}
```

Los prefabs no se pueden cargar desde `Assets/` en ejecución. Mete instancias apagadas
en un `__TEMPLATES` **en el mismo comando que entra en play mode** (al salir de play la
escena recarga desde disco y desaparecen) y clónalas desde el arnés.

## Inyectar teclas

Para que la `Update` del juego vea `wasPressedThisFrame`, el press y el release tienen
que caer en **frames distintos**:

```csharp
InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(Key.Space));
yield return null;   // aquí lo ve el juego
yield return null;
InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
```

No llames a `InputSystem.Update()` a mano: colapsa press y release en un solo ciclo y
la tecla nunca llega. Parece un bug del juego y no lo es — ya pasó una vez y costó dos
rondas de diagnóstico equivocado.

## Comprobación de cordura, obligatoria

Antes de creerte **cualquier** fallo, haz tres saltos seguidos sin nada alrededor.
Si los tres suben ~1.95 u, el arnés es fiable. Si fallan, el problema es tuyo.
Dos de los tres "bugs" encontrados así resultaron ser del arnés.

Ojo también con las aserciones: comparar contra el valor ideal (`aguante == 100`) falla
porque la barra ya bajó mientras esperabas. Compara contra lo que **debe** ser en ese
momento, o usa márgenes.

## Mide, no supongas

Los internos útiles son privados; léelos por reflexión y regístralos **en el momento
del input**. Es lo que distingue "no saltó" de "no pudo saltar":

```csharp
var T = typeof(PlayerController);
T.GetField("isCrouching",  BindingFlags.NonPublic | BindingFlags.Instance);
T.GetMethod("IsGrounded",  BindingFlags.NonPublic | BindingFlags.Instance);
T.GetMethod("CeilingAbove",BindingFlags.NonPublic | BindingFlags.Instance);
```

Para aislar un obstáculo, silencia el spawner poniendo `obstacleTypes` a un array vacío
por reflexión y clona a mano solo el que quieras probar.

## Qué probar

Un cambio de jugabilidad no está verificado hasta que se probó el **antes y el después
del momento interesante**. El salto después del andamio falló cuando el andamio en sí
pasaba bien. Añade siempre alguna sonda fuera del camino feliz: saltar dentro del túnel,
doble toque en el aire, tocar dos veces el mismo recogible.

## Limpieza

Borra el script temporal y sus objetos, vuelve a guardar la escena, y borra el récord
de prueba (`PlayerPrefs.DeleteKey("MejorTiempo")`) para no dejarle al usuario una marca
que no hizo él. Comprobación final: `ObstaclesContainer` con 0 hijos y 11 tipos.
