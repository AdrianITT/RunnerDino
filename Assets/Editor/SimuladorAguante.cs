using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Calibra la barra de aguante de los 15 niveles. Menú: RunnerDino > Calibrar aguante.
//
// Por qué un simulador y no el bot: lo que decide si la barra llega es la VARIANZA (D8),
// cuántos tacos y Peptos te tocan al azar, y para medir una varianza hacen falta cientos
// de partidas por nivel. Con el bot serían horas; aquí son segundos.
//
// Reproduce la lógica del ObstacleSpawner: rampa de velocidad, respiro entre tramos
// trazado a velocidad máxima, elección uniforme entre tramos elegibles (dificultad,
// roster y distancia mínima), colocación por llegada (D11), zonas que cambian la
// velocidad y el rescate de Pepto con la barra baja (D14). Si el spawner cambia, esto
// hay que tocarlo a la vez.
public static class SimuladorAguante
{
    const int Corridas = 400;
    const float Dt = 0.05f;

    // Cómo juega cada tipo de jugador con lo que no mata
    struct Perfil
    {
        public string nombre;
        public float evitaTaco, cogePepto, evitaCharco;
        public Perfil(string n, float t, float p, float c) { nombre = n; evitaTaco = t; cogePepto = p; evitaCharco = c; }
    }
    static readonly Perfil Bueno = new Perfil("bueno", 1.0f, 1.0f, 0.5f);
    static readonly Perfil Medio = new Perfil("medio", 0.6f, 0.7f, 0.2f);
    static readonly Perfil Bot   = new Perfil("bot",   0.0f, 1.0f, 0.0f);   // el arnés de pruebas: pisa todo

    class Pieza
    {
        public float ancho, minDist, factorVel = 1f;
        public bool esZona; public float zFactor = 1f, zDuracion, zAguante;
    }

    class Entorno
    {
        public List<PatronData> tramos;
        public Dictionary<GameObject, Pieza> piezas;
        public Dictionary<PatronData, bool> traePepto;
        public float recorrido, bajada, maximo, umbral;
        // Metros desde que aparece el baño hasta que el dino lo TOCA (que es cuando para
        // el reloj): de borde a borde, no de centro a centro.
        public float recorridoBano;
    }

    // Objetivos por nivel para el jugador "medio": mediana de barra al llegar (holgado al
    // principio, apretado al final) y fracción de partidas perdidas que se tolera. Los
    // niveles 1-4 no tienen tacos ni Pepto: ahí manda la mediana.
    static float ObjetivoMediana(int n) => Mathf.Lerp(45f, 12f, (n - 1) / 14f);
    static float ObjetivoFallo(int n) => n <= 4 ? 0.01f : Mathf.Lerp(0.03f, 0.15f, (n - 5) / 10f);
    const float FalloMaxBueno = 0.01f;

    [MenuItem("RunnerDino/Calibrar aguante")]
    static void Menu() => Debug.Log(Calibrar(true));

    public static string Calibrar(bool escribir)
    {
        var log = new System.Text.StringBuilder();
        var en = Preparar(out string error);
        if (en == null) return error;

        log.AppendLine("=== Calibrar aguante === base " + en.bajada + "/s, máximo " + en.maximo
                       + ", rescate bajo " + (en.umbral * 100f).ToString("0") + "%, " + Corridas + " partidas por perfil");
        log.AppendLine("nivel                  mult | medio: mediana falla (obj) | bueno: mediana falla | bot: mediana falla");

        for (int n = 1; n <= 15; n++)
        {
            var nv = AssetDatabase.LoadAssetAtPath<NivelData>("Assets/Niveles/Nivel_" + n.ToString("00") + ".asset");
            if (nv == null) continue;

            // El multiplicador más alto (barra más exigente) que cumple los tres objetivos.
            // Subir el multiplicador solo empeora las tres cosas, así que basta una bisección.
            float lo = 0.3f, hi = 2.0f;
            for (int it = 0; it < 14; it++)
            {
                float m = (lo + hi) * 0.5f;
                if (Cumple(nv, n, m, en)) lo = m; else hi = m;
            }
            float mult = Mathf.Floor(lo * 100f) / 100f;

            Lote(nv, Medio, mult, en, n, out float mm, out float fm);
            Lote(nv, Bueno, mult, en, n, out float mb, out float fb);
            Lote(nv, Bot,   mult, en, n, out float mo, out float fo);
            log.AppendLine("N" + n.ToString("00") + " " + nv.titulo.PadRight(18) + " " + mult.ToString("0.00")
                + " |        " + mm.ToString("0").PadLeft(3) + "  " + (fm * 100f).ToString("0").PadLeft(3) + "% ("
                + (ObjetivoFallo(n) * 100f).ToString("0") + "%)"
                + " |        " + mb.ToString("0").PadLeft(3) + "  " + (fb * 100f).ToString("0").PadLeft(3) + "%"
                + " |      " + mo.ToString("0").PadLeft(3) + "  " + (fo * 100f).ToString("0").PadLeft(3) + "%");

            if (escribir) { nv.aguanteMultiplicador = mult; EditorUtility.SetDirty(nv); }
        }
        if (escribir) AssetDatabase.SaveAssets();
        log.Append(escribir ? "=== multiplicadores escritos en los 15 niveles ===" : "=== solo informe, nada escrito ===");
        return log.ToString();
    }

    // Informe con los multiplicadores que ya tienen los niveles, sin buscar ni escribir
    public static string Informe()
    {
        var en = Preparar(out string error);
        if (en == null) return error;
        var log = new System.Text.StringBuilder("=== Aguante con los multiplicadores actuales ===\n");
        for (int n = 1; n <= 15; n++)
        {
            var nv = AssetDatabase.LoadAssetAtPath<NivelData>("Assets/Niveles/Nivel_" + n.ToString("00") + ".asset");
            if (nv == null) continue;
            Lote(nv, Medio, nv.aguanteMultiplicador, en, n, out float mm, out float fm);
            Lote(nv, Bueno, nv.aguanteMultiplicador, en, n, out float mb, out float fb);
            log.AppendLine("N" + n.ToString("00") + " mult " + nv.aguanteMultiplicador.ToString("0.00")
                + " | medio " + mm.ToString("0") + " / " + (fm * 100f).ToString("0") + "%"
                + " | bueno " + mb.ToString("0") + " / " + (fb * 100f).ToString("0") + "%");
        }
        return log.ToString();
    }

    // ---------------------------------------------------------------------------------
    // Estrellas
    //
    // Tres estrellas independientes (D17): llegar, RÁPIDO y AGUANTE. Los listones se fijan
    // con lo que de verdad sale al jugar ESE nivel, no con una regla común:
    //   RÁPIDO:  tiempo dentro de la mitad más rápida del jugador bueno
    //   AGUANTE: barra al llegar igual o mejor que la mediana del jugador bueno
    // En un nivel sin zonas ni recogibles (1-2) todos tardan y aguantan lo mismo, y llegar
    // ya da las 3: no hay nada más que el jugador pueda hacer ahí.
    // ---------------------------------------------------------------------------------
    const float ToleranciaReloj = 0.3f;   // diferencia simulador / juego y pasos de frame

    [MenuItem("RunnerDino/Calibrar estrellas")]
    static void MenuEstrellas() => Debug.Log(CalibrarEstrellas(true));

    public static string CalibrarEstrellas(bool escribir)
    {
        var en = Preparar(out string error);
        if (en == null) return error;
        // D17: tres estrellas independientes. RÁPIDO = la mitad más rápida del jugador
        // bueno; AGUANTE = llegar con la barra que saca el jugador bueno en su partida
        // mediana. Las dos con un pequeño margen por la diferencia simulador / juego.
        var log = new System.Text.StringBuilder("=== Calibrar estrellas (llegar + rápido + aguante) ===\n");
        log.AppendLine("nivel                  rápido<=  barra>= | bueno 1*/2*/3*   | medio 1*/2*/3*");

        for (int n = 1; n <= 15; n++)
        {
            var nv = AssetDatabase.LoadAssetAtPath<NivelData>("Assets/Niveles/Nivel_" + n.ToString("00") + ".asset");
            if (nv == null) continue;
            float neutro = nv.TiempoNeutro;
            var pb = Partidas(nv, Bueno, en, n);
            var pm = Partidas(nv, Medio, en, n);
            var tb = new List<float>(); var bb = new List<float>();
            foreach (var p in pb) { tb.Add(p.x); bb.Add(p.y); }
            tb.Sort(); bb.Sort();

            float tRapido = Percentil(tb, 0.50f) + ToleranciaReloj;
            float barra = Mathf.Clamp01(Percentil(bb, 0.50f) - ToleranciaBarra);

            if (escribir)
            {
                nv.margenRapido = tRapido / neutro;
                nv.barraEstrella = barra;
                EditorUtility.SetDirty(nv);
            }

            log.AppendLine("N" + n.ToString("00") + " " + nv.titulo.PadRight(18) + " "
                + tRapido.ToString("0.0").PadLeft(7) + " " + (barra * 100f).ToString("0").PadLeft(6) + "% | "
                + Reparto(pb, nv, tRapido, barra) + " | " + Reparto(pm, nv, tRapido, barra));
        }
        if (escribir) AssetDatabase.SaveAssets();
        log.Append(escribir ? "=== márgenes de estrellas escritos ===" : "=== solo informe ===");
        return log.ToString();
    }

    const float ToleranciaBarra = 0.02f;   // 2 puntos de barra: el reloj del juego y el
                                           // del simulador no bajan exactamente igual

    // (tiempo de reloj, fracción de barra al llegar) de las partidas que llegan al baño
    static List<Vector2> Partidas(NivelData nv, Perfil perfil, Entorno en, int n)
    {
        var rng = new System.Random(5000 * n + perfil.nombre.Length);
        var l = new List<Vector2>();
        for (int r = 0; r < Corridas; r++)
        {
            float fin = UnaPartida(nv, perfil, nv.aguanteMultiplicador, en, rng);
            if (fin > 0f) l.Add(new Vector2(UltimoTiempo, fin / en.maximo));
        }
        return l;
    }

    // Porcentaje de partidas ganadas que sacan 1, 2 y 3 estrellas con estos listones
    static string Reparto(List<Vector2> partidas, NivelData nv, float tRapido, float barra)
    {
        if (partidas.Count == 0) return "   sin victorias  ";
        int[] c = new int[4];
        foreach (var p in partidas)
            c[1 + (p.x <= tRapido ? 1 : 0) + (p.y >= barra ? 1 : 0)]++;
        float k = 100f / partidas.Count;
        return (c[1] * k).ToString("0").PadLeft(3) + "/" + (c[2] * k).ToString("0").PadLeft(3) + "/" + (c[3] * k).ToString("0").PadLeft(3) + "%";
    }

    static float Percentil(List<float> ordenada, float p)
    {
        if (ordenada.Count == 0) return 0f;
        return ordenada[Mathf.Clamp(Mathf.FloorToInt(p * (ordenada.Count - 1)), 0, ordenada.Count - 1)];
    }

    // Tiempo de una partida de un nivel cualquiera (sin barra): para contrastar con el juego
    public static float TiempoSimulado(NivelData nv)
    {
        var en = Preparar(out _);
        UnaPartida(nv, Bueno, 0f, en, new System.Random(1));
        return UltimoTiempo;
    }

    static bool Cumple(NivelData nv, int n, float mult, Entorno en)
    {
        Lote(nv, Medio, mult, en, n, out float med, out float fm);
        if (med < ObjetivoMediana(n) || fm > ObjetivoFallo(n)) return false;
        Lote(nv, Bueno, mult, en, n, out _, out float fb);
        return fb <= FalloMaxBueno;
    }

    // Mismas semillas para cada multiplicador ("números aleatorios comunes"): así la
    // bisección compara partidas iguales y no ruido de una tirada a otra.
    static void Lote(NivelData nv, Perfil perfil, float mult, Entorno en, int n,
                     out float mediana, out float falla)
    {
        var rng = new System.Random(1000 * n + perfil.nombre.Length);
        var finales = new List<float>(Corridas);
        int fallos = 0;
        for (int r = 0; r < Corridas; r++)
        {
            float fin = UnaPartida(nv, perfil, mult, en, rng);
            if (fin <= 0f) { fallos++; finales.Add(0f); } else finales.Add(fin);
        }
        finales.Sort();
        mediana = finales[finales.Count / 2];
        falla = (float)fallos / Corridas;
    }

    struct Pendiente { public float llegada; public Pieza pieza; }
    static readonly List<Pendiente> pendientes = new List<Pendiente>();
    static readonly List<PatronData> posibles = new List<PatronData>();
    static readonly List<PatronData> conPepto = new List<PatronData>();

    // Cuántas piezas de cada tipo salen de media en una partida del nivel, sin barra (mult 0,
    // así no entra el rescate). Sirve para contrastar el simulador con el juego real: si el
    // spawner y esto dejan de coincidir, la calibración no vale.
    public static Dictionary<string, float> ContarPiezas(NivelData nv, int corridas)
    {
        var en = Preparar(out _);
        var total = new Dictionary<string, int>();
        var rng = new System.Random(7);
        for (int r = 0; r < corridas; r++) UnaPartida(nv, Bueno, 0f, en, rng, total);
        var media = new Dictionary<string, float>();
        foreach (var kv in total) media[kv.Key] = (float)kv.Value / corridas;
        return media;
    }

    // Tiempo de reloj de la última partida simulada que llegó al baño
    public static float UltimoTiempo { get; private set; }

    // Devuelve la barra al llegar al baño, o 0 si se la hizo antes
    static float UnaPartida(NivelData nv, Perfil perfil, float mult, Entorno en, System.Random rng,
                            Dictionary<string, int> contador = null)
    {
        pendientes.Clear();
        float t = 0f, dist = 0f, baseVel = nv.velocidadInicial, reloj = 0f;
        float factor = 1f, factorQueda = 0f;
        float proximo = nv.respiroMax;
        float ag = en.maximo, bajada = en.bajada * mult;
        bool bano = false; float llegadaBano = float.MaxValue;

        while (t < 600f)
        {
            t += Dt;
            reloj += Dt;
            if (reloj >= nv.segundosPorSubida) { baseVel = Mathf.Min(baseVel + nv.subidaVelocidad, nv.velocidadMaxima); reloj = 0f; }
            if (factorQueda > 0f) { factorQueda -= Dt; if (factorQueda <= 0f) factor = 1f; }
            float vel = baseVel * factor;
            dist += vel * Dt;

            ag -= bajada * Dt;
            if (ag <= 0f) return 0f;

            for (int i = pendientes.Count - 1; i >= 0; i--)
            {
                if (pendientes[i].llegada > dist) continue;
                var pz = pendientes[i].pieza;
                pendientes.RemoveAt(i);
                bool toca = true;
                if (pz.zAguante < 0f) toca = rng.NextDouble() >= perfil.evitaTaco;
                else if (pz.zAguante > 0f) toca = rng.NextDouble() < perfil.cogePepto;
                else if (pz.zFactor < 1f) toca = rng.NextDouble() >= perfil.evitaCharco;
                if (!toca) continue;
                if (pz.zFactor != 1f && pz.zDuracion > 0f) { factor = pz.zFactor; factorQueda = pz.zDuracion; }
                if (pz.zAguante != 0f) { ag = Mathf.Clamp(ag + pz.zAguante, 0f, en.maximo); if (ag <= 0f) return 0f; }
            }

            if (bano) { if (dist >= llegadaBano) { UltimoTiempo = t; return ag; } continue; }
            if (dist >= nv.distanciaMeta) { bano = true; llegadaBano = dist + en.recorridoBano; continue; }
            if (t < proximo) continue;

            posibles.Clear();
            foreach (var p in en.tramos)
            {
                if (p.entradas == null || p.entradas.Length == 0) continue;
                if (p.dificultad < nv.dificultadMin || p.dificultad > nv.dificultadMax) continue;
                bool vale = true;
                foreach (var e in p.entradas)
                    if (e == null || e.prefab == null || !en.piezas.ContainsKey(e.prefab)
                        || dist < en.piezas[e.prefab].minDist || !nv.Permite(e.prefab)) { vale = false; break; }
                if (vale) posibles.Add(p);
            }
            if (posibles.Count == 0) { proximo = t + nv.respiroMin; continue; }

            PatronData elegido = null;
            if (ag / en.maximo < en.umbral)
            {
                conPepto.Clear();
                foreach (var p in posibles) if (en.traePepto[p]) conPepto.Add(p);
                if (conPepto.Count > 0) elegido = conPepto[rng.Next(conPepto.Count)];
            }
            if (elegido == null) elegido = posibles[rng.Next(posibles.Count)];

            float largo = 0f, acelera = 1f;
            foreach (var e in elegido.entradas)
            {
                if (en.piezas[e.prefab].zFactor > acelera) acelera = en.piezas[e.prefab].zFactor;
                if (contador != null)
                    contador[e.prefab.name] = (contador.TryGetValue(e.prefab.name, out int k) ? k : 0) + 1;
                var pz = en.piezas[e.prefab];
                largo = Mathf.Max(largo, e.offsetX + pz.ancho / pz.factorVel);
                if (pz.esZona) pendientes.Add(new Pendiente { llegada = dist + en.recorrido + e.offsetX, pieza = pz });
            }
            float hueco = Mathf.Lerp(nv.respiroMin, nv.respiroMax, (float)rng.NextDouble()) * nv.velocidadMaxima * acelera;
            proximo = t + (largo + hueco) / Mathf.Max(0.1f, vel);
        }
        return ag;
    }

    static Entorno Preparar(out string error)
    {
        error = null;
        var spawner = Object.FindFirstObjectByType<ObstacleSpawner>();
        var jugador = Object.FindFirstObjectByType<PlayerController>();
        var aguante = Object.FindFirstObjectByType<Aguante>();
        if (spawner == null || jugador == null || aguante == null)
        {
            error = "Calibrar aguante: abre la escena del juego.";
            return null;
        }

        var sso = new SerializedObject(spawner);
        var aso = new SerializedObject(aguante);
        var en = new Entorno
        {
            recorrido = sso.FindProperty("spawnPositionX").floatValue - jugador.transform.position.x,
            umbral = sso.FindProperty("umbralRescate").floatValue,
            bajada = aso.FindProperty("bajadaPorSegundo").floatValue,
            maximo = aso.FindProperty("maxAguante").floatValue,
            piezas = Medir(sso),
            tramos = new List<PatronData>(),
            traePepto = new Dictionary<PatronData, bool>()
        };

        // El reloj para cuando el borde izquierdo del baño toca el borde derecho del dino
        en.recorridoBano = en.recorrido;
        var bano = sso.FindProperty("bathroomPrefab").objectReferenceValue as GameObject;
        if (bano != null)
        {
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(bano);
            try
            {
                inst.transform.position = Vector3.zero;
                Physics2D.SyncTransforms();
                float izq = 0f;
                foreach (var c in inst.GetComponentsInChildren<Collider2D>()) izq = Mathf.Min(izq, c.bounds.min.x);
                float frenteDino = jugador.GetComponent<Collider2D>().bounds.max.x - jugador.transform.position.x;
                en.recorridoBano = en.recorrido + izq - frenteDino;
            }
            finally { Object.DestroyImmediate(inst); }
        }
        var pr = sso.FindProperty("patrones");
        for (int i = 0; i < pr.arraySize; i++)
            if (pr.GetArrayElementAtIndex(i).objectReferenceValue is PatronData p)
            {
                en.tramos.Add(p);
                bool si = false;
                foreach (var e in p.entradas)
                    if (e != null && e.prefab != null && en.piezas.ContainsKey(e.prefab) && en.piezas[e.prefab].zAguante > 0f) si = true;
                en.traePepto[p] = si;
            }
        return en;
    }

    static Dictionary<GameObject, Pieza> Medir(SerializedObject sso)
    {
        var d = new Dictionary<GameObject, Pieza>();
        var tipos = sso.FindProperty("obstacleTypes");
        for (int i = 0; i < tipos.arraySize; i++)
        {
            var e = tipos.GetArrayElementAtIndex(i);
            var pre = e.FindPropertyRelative("prefab").objectReferenceValue as GameObject;
            if (pre == null) continue;
            var pz = new Pieza { minDist = e.FindPropertyRelative("minDistance").floatValue };

            var inst = (GameObject)PrefabUtility.InstantiatePrefab(pre);
            try
            {
                inst.transform.position = new Vector3(0f, e.FindPropertyRelative("spawnY").floatValue, 0f);
                Physics2D.SyncTransforms();
                foreach (var col in inst.GetComponentsInChildren<Collider2D>())
                    pz.ancho = Mathf.Max(pz.ancho, col.bounds.max.x);   // borde derecho desde x=0
            }
            finally { Object.DestroyImmediate(inst); }

            var bola = pre.GetComponent<RollingBall>();
            if (bola != null) pz.factorVel = bola.SpeedMultiplier;

            var zona = pre.GetComponentInChildren<SpeedZone>(true);
            if (zona != null)
            {
                pz.esZona = true;
                var zso = new SerializedObject(zona);
                pz.zFactor = zso.FindProperty("factor").floatValue;
                pz.zDuracion = zso.FindProperty("duration").floatValue;
                pz.zAguante = zso.FindProperty("aguanteDelta").floatValue;
            }
            d[pre] = pz;
        }
        return d;
    }
}
