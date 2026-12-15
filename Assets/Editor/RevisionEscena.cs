using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Impide darle a Play con obstáculos colocados a mano en la escena.
//
// En este juego todos los obstáculos los crea el ObstacleSpawner. Uno colocado en la escena
// es siempre un error, y de los caros: aparece en TODOS los niveles, al arrancar, delante
// del dino. Ya pasó: una viga suelta que quedó de mover cosas en el editor tenía su cable
// apagado y no se veía; al encender el cable en el prefab, mataba al dino nada más empezar.
//
// Revisa al pulsar Play y también desde el menú RunnerDino > Revisar escena.
[InitializeOnLoad]
public static class RevisionEscena
{
    static RevisionEscena()
    {
        EditorApplication.playModeStateChanged += AlCambiarModo;
    }

    [MenuItem("RunnerDino/Revisar escena")]
    static void Menu()
    {
        var sueltos = Sueltos();
        if (sueltos.Count == 0) Debug.Log("Revisar escena: sin obstáculos sueltos.");
        else Informar(sueltos, false);
    }

    static void AlCambiarModo(PlayModeStateChange cambio)
    {
        if (cambio != PlayModeStateChange.ExitingEditMode) return;
        var sueltos = Sueltos();
        if (sueltos.Count == 0) return;

        // Solo frena el Play si alguno está ACTIVO: es el que de verdad mata al empezar.
        // Los inactivos se avisan igual, porque pueden encenderse con un cambio en el prefab
        // (exactamente lo que pasó con el cable).
        bool hayActivos = false;
        foreach (var go in sueltos) if (go.activeInHierarchy) hayActivos = true;
        Informar(sueltos, hayActivos);
        if (hayActivos) EditorApplication.isPlaying = false;
    }

    static void Informar(List<GameObject> sueltos, bool frenado)
    {
        var sb = new System.Text.StringBuilder();
        sb.Append(frenado ? "PLAY CANCELADO: hay obstáculos colocados a mano en la escena. "
                          : "Aviso: hay obstáculos colocados a mano en la escena. ");
        sb.Append("Los obstáculos los crea el spawner; estos sobran (están seleccionados):");
        foreach (var go in sueltos)
            sb.Append("\n  - " + Ruta(go.transform) + (go.activeInHierarchy ? "" : "  (inactivo)"));
        Debug.LogError(sb.ToString());
        Selection.objects = sueltos.ToArray();
    }

    // Raíces de cualquier cosa que se comporte como obstáculo y no esté donde debe
    public static List<GameObject> Sueltos()
    {
        var res = new List<GameObject>();
        var vistos = new HashSet<GameObject>();
        var cont = GameObject.Find("ObstaclesContainer");

        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!PareceObstaculo(t.gameObject)) continue;
            if (t.root.name == "__TEMPLATES") continue;          // plantillas del arnés de pruebas
            // Dentro del contenedor solo son legítimos en ejecución; en edición sobran
            var raiz = Raiz(t, cont);
            if (vistos.Add(raiz)) res.Add(raiz);
        }
        return res;
    }

    static bool PareceObstaculo(GameObject go)
    {
        if (go.GetComponent<HangingBeam>() || go.GetComponent<RollingBall>()
            || go.GetComponent<ObstacleMovement>() || go.GetComponent<SpeedZone>()) return true;
        var col = go.GetComponent<Collider2D>();
        return col != null && go.CompareTag("Obstacle");
    }

    // Sube hasta el hijo directo del contenedor, o hasta la raíz de la escena: es lo que hay
    // que borrar entero, no solo la pieza con el collider.
    static GameObject Raiz(Transform t, GameObject cont)
    {
        while (t.parent != null && (cont == null || t.parent != cont.transform)) t = t.parent;
        return t.gameObject;
    }

    static string Ruta(Transform t)
    {
        string r = t.name;
        for (var p = t.parent; p != null; p = p.parent) r = p.name + "/" + r;
        return r;
    }
}
