using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Comprueba que todos los tramos (PatronData) se pueden pasar. Menú: RunnerDino > Validar tramos.
//
// Existe porque la regla de espaciado no es intuitiva y ya se rompió una vez sin que nadie
// lo notara: el primer validador pedía 0.45 s de "reacción" entre dos obstáculos de salto y
// daba los 15 tramos por buenos, pero el salto pasa 0.748 s en el aire y el dino aterrizaba
// encima del segundo bloque (DECISIONS.md, D9). El vuelo se calcula aquí de la física real
// del jugador, no se escribe a mano: si cambia jumpForce o gravityScale, la regla cambia sola.
//
// Los offsetX de un tramo son METROS DE LLEGADA (D11), así que todo se pasa a segundos con
// la misma velocidad, incluida la bola, que el spawner ya coloca por llegada.
public static class ValidadorPatrones
{
    const float Reaccion = 0.22f;   // antelación con la que se pulsa saltar antes del obstáculo

    [MenuItem("RunnerDino/Validar tramos")]
    static void Menu()
    {
        int fallos = Validar(out string informe);
        if (fallos == 0) Debug.Log(informe);
        else Debug.LogError(informe);
    }

    // Devuelve cuántos tramos fallan. Público para poder llamarlo desde comandos y pruebas.
    public static int Validar(out string informe)
    {
        var log = new System.Text.StringBuilder();

        var spawner = Object.FindFirstObjectByType<ObstacleSpawner>();
        var jugador = Object.FindFirstObjectByType<PlayerController>();
        var suelo = GameObject.Find("Ground");
        if (spawner == null || jugador == null || suelo == null)
        {
            informe = "Validar tramos: abre la escena del juego (hace falta el spawner, el jugador y el Ground).";
            return 1;
        }

        // --- Física del salto, leída del jugador ---
        var so = new SerializedObject(jugador);
        float fuerza = so.FindProperty("jumpForce").floatValue;
        float g = Mathf.Abs(Physics2D.gravity.y) * jugador.GetComponent<Rigidbody2D>().gravityScale;
        float vuelo = 2f * fuerza / g;

        // --- Velocidad de peor caso: la máxima de cualquier nivel ---
        float vel = 0f;
        foreach (var guid in AssetDatabase.FindAssets("t:NivelData"))
        {
            var n = AssetDatabase.LoadAssetAtPath<NivelData>(AssetDatabase.GUIDToAssetPath(guid));
            if (n != null && n.velocidadMaxima > vel) vel = n.velocidadMaxima;
        }
        if (vel <= 0f) vel = 11f;

        // --- Ancho y "verbo" de cada obstáculo del catálogo ---
        Medir(spawner, jugador, suelo, out var ancho, out var verbo, out var acel, out var acelDur);

        log.AppendLine("=== Validar tramos ===");
        log.AppendLine("vuelo del salto " + vuelo.ToString("0.000") + " s (jumpForce " + fuerza
                       + ", g " + g.ToString("0.0") + ") · velocidad de peor caso " + vel + " m/s");

        int fallos = 0, total = 0;

        // --- Empalme entre tramos: el respiro de CADA nivel tiene que cubrir un vuelo entero,
        // o el primer obstáculo del tramo siguiente cae dentro del salto del último ---
        foreach (var guid in AssetDatabase.FindAssets("t:NivelData"))
        {
            var n = AssetDatabase.LoadAssetAtPath<NivelData>(AssetDatabase.GUIDToAssetPath(guid));
            if (n == null) continue;
            if (n.respiroMin < vuelo + 0.05f)
            {
                fallos++;
                log.AppendLine("[!!] " + n.name + ": respiroMin " + n.respiroMin.ToString("0.00")
                               + " s es menor que el vuelo + margen (" + (vuelo + 0.05f).ToString("0.00") + " s)");
            }
            // En infinito el respiro baja con la distancia: el que hay que mirar es el final
            if (n.infinito && n.respiroMinFinal < vuelo + 0.05f)
            {
                fallos++;
                log.AppendLine("[!!] " + n.name + ": respiroMinFinal " + n.respiroMinFinal.ToString("0.00")
                               + " s es menor que el vuelo + margen (" + (vuelo + 0.05f).ToString("0.00") + " s)");
            }
            if (n.respiroMax < n.respiroMin)
            {
                fallos++;
                log.AppendLine("[!!] " + n.name + ": respiroMax es menor que respiroMin");
            }
        }

        // --- Cada tramo del proyecto, no solo los enganchados al spawner ---
        foreach (var guid in AssetDatabase.FindAssets("t:PatronData"))
        {
            var p = AssetDatabase.LoadAssetAtPath<PatronData>(AssetDatabase.GUIDToAssetPath(guid));
            if (p == null || p.entradas == null) continue;
            total++;
            bool ok = true;
            var det = new System.Text.StringBuilder();

            for (int i = 0; i + 1 < p.entradas.Length; i++)
            {
                var a = p.entradas[i]; var b = p.entradas[i + 1];
                if (a == null || b == null || a.prefab == null || b.prefab == null)
                {
                    ok = false; det.Append("\n     entrada vacía en la posición " + (i + 1)); continue;
                }
                string na = a.prefab.name, nb = b.prefab.name;
                if (!verbo.ContainsKey(na) || !verbo.ContainsKey(nb))
                {
                    ok = false; det.Append("\n     " + (verbo.ContainsKey(na) ? nb : na) + " no está en el catálogo del spawner");
                    continue;
                }
                // Un recogible o una zona no pide acción: puede ir pegado o incluso dentro
                if (verbo[nb] == "nada") continue;

                // ...pero tampoco puede TAPAR un par. b se compara con el último obstáculo
                // que pedía acción, no con su vecino: en "bloque, taco, triplay" el que
                // importa es bloque -> triplay, y comparando vecinos nunca se miraba.
                for (int k = i; k >= 0; k--)
                {
                    var c = p.entradas[k];
                    if (c != null && c.prefab != null && verbo.TryGetValue(c.prefab.name, out var vc) && vc != "nada")
                    { a = c; na = c.prefab.name; break; }
                }

                // Una zona que acelera (piso mojado, taco si se lo come) delante del par lo
                // hace llegar más deprisa: el mismo hueco en metros dura menos. Se mide a la
                // velocidad acelerada si el efecto sigue vivo cuando llega b. Sin esto el
                // "Mojado y dos" pasaba con bloques a 0.57 s, menos que un salto.
                float v = vel;
                for (int k = 0; k <= i; k++)
                {
                    var z = p.entradas[k];
                    if (z == null || z.prefab == null || !acel.TryGetValue(z.prefab.name, out float f)) continue;
                    if (b.offsetX - z.offsetX <= f * vel * acelDur[z.prefab.name]) v = Mathf.Max(v, vel * f);
                }

                float sep = (b.offsetX - a.offsetX) / v;
                float pide;
                if (verbo[na] == "saltar")
                    pide = verbo[nb] == "saltar" ? vuelo + 0.05f            // aterrizar y volver a saltar
                                                 : vuelo - Reaccion + 0.07f; // aterrizar y agacharse
                else if (verbo[na] == "agachar")
                    pide = ancho[na] / v + (verbo[nb] == "saltar" ? 0.35f : 0.15f); // desde la SALIDA del techo
                else
                    pide = 0.15f;

                if (sep < pide - 0.001f)
                {
                    ok = false;
                    det.Append("\n     " + na + " (" + verbo[na] + ") -> " + nb + " (" + verbo[nb] + "): "
                               + sep.ToString("0.00") + " s" + (v > vel ? " (acelerado x" + (v / vel).ToString("0.00") + ")" : "")
                               + ", pide " + pide.ToString("0.00")
                               + " s -> mover " + nb + " " + ((pide - sep) * v).ToString("0.0") + " m a la derecha");
                }
            }

            if (!ok) { fallos++; log.Append("[!!] d" + p.dificultad + " " + p.titulo + " (" + p.name + ")").Append(det).AppendLine(); }
        }

        log.Append("=== " + total + " tramos, " + fallos + " con problemas ===");
        informe = log.ToString();
        return fallos;
    }

    // Instancia cada prefab del catálogo a su altura y mira sus colliders.
    // "saltar" = algo que mata a ras de suelo; "agachar" = techo que deja pasar agachado;
    // "nada" = recogible o zona.
    static void Medir(ObstacleSpawner spawner, PlayerController jugador, GameObject suelo,
                      out Dictionary<string, float> ancho, out Dictionary<string, string> verbo,
                      out Dictionary<string, float> acel, out Dictionary<string, float> acelDur)
    {
        ancho = new Dictionary<string, float>();
        verbo = new Dictionary<string, string>();
        acel = new Dictionary<string, float>();      // solo las zonas que ACELERAN
        acelDur = new Dictionary<string, float>();
        float sueloTop = suelo.GetComponent<Collider2D>().bounds.max.y;
        float techoAgachado = sueloTop + jugador.GetComponent<Collider2D>().bounds.size.y * 0.5f;

        var tipos = new SerializedObject(spawner).FindProperty("obstacleTypes");
        for (int i = 0; i < tipos.arraySize; i++)
        {
            var e = tipos.GetArrayElementAtIndex(i);
            var pre = e.FindPropertyRelative("prefab").objectReferenceValue as GameObject;
            if (pre == null) continue;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(pre);
            try
            {
                inst.transform.position = new Vector3(0f, e.FindPropertyRelative("spawnY").floatValue, 0f);
                Physics2D.SyncTransforms();   // sin esto bounds devuelve la posición vieja
                float w = 0f, bajo = float.MaxValue; bool mata = false;
                foreach (var c in inst.GetComponentsInChildren<Collider2D>())
                {
                    if (c.bounds.size.x > w) w = c.bounds.size.x;
                    if (c.CompareTag("Obstacle")) { mata = true; bajo = Mathf.Min(bajo, c.bounds.min.y); }
                }
                ancho[pre.name] = w;
                verbo[pre.name] = !mata ? "nada" : (bajo > techoAgachado ? "agachar" : "saltar");
                var zona = inst.GetComponentInChildren<SpeedZone>(true);
                if (zona != null && zona.Factor > 1f) { acel[pre.name] = zona.Factor; acelDur[pre.name] = zona.Duracion; }
            }
            finally { Object.DestroyImmediate(inst); }
        }
    }
}
