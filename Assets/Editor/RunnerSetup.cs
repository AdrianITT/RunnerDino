using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Configuración de un solo uso: menú RunnerDino > Configurar escena.
// Crea los prefabs placeholder (bloque, arena, triplay, baño) y conecta la escena.
// Se puede borrar este archivo después de usarlo.
public static class RunnerSetup
{
    const string BasePrefab = "Assets/Prefabs/Obstacle.prefab";

    [MenuItem("RunnerDino/Configurar escena")]
    static void Setup()
    {
        // 1. Prefab base: quitar el spawner que se clonaba a sí mismo
        var root = PrefabUtility.LoadPrefabContents(BasePrefab);
        foreach (var s in root.GetComponents<ObstacleSpawner>()) Object.DestroyImmediate(s);
        if (!root.GetComponent<ObstacleMovement>()) root.AddComponent<ObstacleMovement>();
        var baseRb = root.GetComponent<Rigidbody2D>();
        baseRb.bodyType = RigidbodyType2D.Kinematic;
        PrefabUtility.SaveAsPrefabAsset(root, BasePrefab);
        PrefabUtility.UnloadPrefabContents(root);

        // 2. Medidas de la escena
        var player = Object.FindFirstObjectByType<PlayerController>();
        var ground = GameObject.Find("Ground");
        float groundTop = ground.GetComponent<Collider2D>().bounds.max.y;
        float playerH = player.GetComponent<Collider2D>().bounds.size.y;
        float crouchTop = groundTop + playerH * 0.5f;

        // 3. Prefabs de obstáculos y meta
        var bloque = MakePrefab("Bloque", new Vector2(0.6f, 0.6f), new Color(0.85f, 0.45f, 0.2f), "Obstacle");
        var arena = MakePrefab("MonticuloArena", new Vector2(1.2f, 0.45f), new Color(0.93f, 0.8f, 0.5f), "Obstacle");
        var triplay = MakePrefab("Triplay", new Vector2(0.7f, 2.5f), new Color(0.55f, 0.35f, 0.2f), "Obstacle");
        var bano = MakePrefab("Bano", new Vector2(1f, 2f), new Color(0.3f, 0.6f, 1f), "Finish");

        // 4. Quitar obstáculos sueltos en la escena con spawner propio
        var containerGo = GameObject.Find("ObstaclesContainer");
        foreach (var s in Object.FindObjectsByType<ObstacleSpawner>(FindObjectsSortMode.None))
            if (s.gameObject != containerGo)
                Object.DestroyImmediate(PrefabUtility.GetOutermostPrefabInstanceRoot(s) ?? s.gameObject);

        // 5. Spawner
        var spawner = containerGo.GetComponent<ObstacleSpawner>();
        var so = new SerializedObject(spawner);
        var types = so.FindProperty("obstacleTypes");
        types.arraySize = 3;
        SetType(types.GetArrayElementAtIndex(0), bloque, groundTop + 0.3f, true);
        SetType(types.GetArrayElementAtIndex(1), arena, groundTop + 0.225f, true);
        SetType(types.GetArrayElementAtIndex(2), triplay, crouchTop + 0.12f + 1.25f, false);
        so.FindProperty("container").objectReferenceValue = containerGo.transform;
        so.FindProperty("bathroomPrefab").objectReferenceValue = bano;
        so.FindProperty("bathroomSpawnY").floatValue = groundTop + 1f;
        so.ApplyModifiedProperties();

        // 6. Jugador sobre el suelo, gravedad de runner
        var rb = player.GetComponent<Rigidbody2D>();
        rb.gravityScale = 3f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var p = player.transform.position;
        player.transform.position = new Vector3(-4f, groundTop + playerH * 0.5f + 0.01f, p.z);

        // 7. UI: score arriba a la izquierda, texto de fin centrado
        var canvas = Object.FindFirstObjectByType<Canvas>();
        canvas.transform.localScale = Vector3.one;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var gm = Object.FindFirstObjectByType<GameManager>();
        var gmSo = new SerializedObject(gm);
        var score = (TextMeshProUGUI)gmSo.FindProperty("scoreText").objectReferenceValue;
        Place(score.rectTransform, new Vector2(0, 1), new Vector2(40, -40), new Vector2(600, 100));
        score.alignment = TextAlignmentOptions.TopLeft;
        score.fontSize = 56;

        var endTextGo = GameObject.Find("GameOverText") ?? Object.Instantiate(score.gameObject, canvas.transform);
        endTextGo.name = "GameOverText";
        var endText = endTextGo.GetComponent<TextMeshProUGUI>();
        Place(endText.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1400, 600));
        endText.alignment = TextAlignmentOptions.Center;
        endText.fontSize = 80;
        endText.color = Color.white;
        endText.text = "";

        gmSo.FindProperty("spawner").objectReferenceValue = spawner;
        gmSo.FindProperty("gameOverText").objectReferenceValue = endText;
        gmSo.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
        EditorSceneManager.SaveOpenScenes();
        Debug.Log($"RunnerDino configurado. Suelo en y={groundTop:F2}, altura dino={playerH:F2}");
    }

    // Viga que cae de una grúa y queda colgando a la altura de la cabeza.
    // Raíz sin escala (Rigidbody + HangingBeam) con dos hijos: la viga y el cable.
    [MenuItem("RunnerDino/Agregar viga de grúa")]
    static void AddCraneBeam()
    {
        var player = Object.FindFirstObjectByType<PlayerController>();
        float groundTop = GameObject.Find("Ground").GetComponent<Collider2D>().bounds.max.y;
        float playerH = player.GetComponent<Collider2D>().bounds.size.y;
        float crouchTop = groundTop + playerH * 0.5f;
        const float beamH = 0.3f;

        var sprite = AssetDatabase.LoadAssetAtPath<GameObject>(BasePrefab).GetComponent<SpriteRenderer>().sprite;

        var root = new GameObject("Viga");
        root.tag = "Obstacle";
        var rb = root.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        root.AddComponent<HangingBeam>();

        // Viga: ancha y delgada, color amarillo de obra
        MakePart(root, "Viga", sprite, new Vector2(2f, beamH), Vector2.zero, new Color(0.95f, 0.75f, 0.1f));
        // Cable: sube hasta fuera de pantalla; tiene collider para que no se pueda saltar la viga
        MakePart(root, "Cable", sprite, new Vector2(0.06f, 10f), new Vector2(0f, beamH * 0.5f + 5f), new Color(0.2f, 0.2f, 0.2f));

        const string path = "Assets/Prefabs/Viga.prefab";
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);

        // Agregar al spawner (o actualizar si ya estaba)
        var spawner = GameObject.Find("ObstaclesContainer").GetComponent<ObstacleSpawner>();
        var so = new SerializedObject(spawner);
        var types = so.FindProperty("obstacleTypes");
        int i = 0;
        while (i < types.arraySize && types.GetArrayElementAtIndex(i).FindPropertyRelative("prefab").objectReferenceValue != prefab) i++;
        if (i == types.arraySize) types.arraySize++;
        // Parte de abajo de la viga 0.12 por encima de la cabeza agachada
        SetType(types.GetArrayElementAtIndex(i), prefab, crouchTop + 0.12f + beamH * 0.5f, false);
        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(spawner.gameObject.scene);
        EditorSceneManager.SaveOpenScenes();
        Debug.Log($"Viga de grúa agregada al spawner ({types.arraySize} tipos de obstáculo).");
    }

    static void MakePart(GameObject parent, string name, Sprite sprite, Vector2 size, Vector2 pos, Color color)
    {
        var go = new GameObject(name);
        go.tag = "Obstacle";
        go.transform.SetParent(parent.transform, false);
        go.transform.localPosition = pos;
        go.transform.localScale = new Vector3(size.x, size.y, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        go.AddComponent<BoxCollider2D>().isTrigger = true;
    }

    static GameObject MakePrefab(string name, Vector2 size, Color color, string tag)
    {
        string path = $"Assets/Prefabs/{name}.prefab";
        if (!AssetDatabase.LoadAssetAtPath<GameObject>(path)) AssetDatabase.CopyAsset(BasePrefab, path);
        var go = PrefabUtility.LoadPrefabContents(path);
        go.name = name;
        go.tag = tag;
        go.transform.localScale = new Vector3(size.x, size.y, 1f);
        go.GetComponent<SpriteRenderer>().color = color;
        go.GetComponent<Collider2D>().isTrigger = true;
        var saved = PrefabUtility.SaveAsPrefabAsset(go, path);
        PrefabUtility.UnloadPrefabContents(go);
        return saved;
    }

    static void SetType(SerializedProperty t, GameObject prefab, float y, bool groups)
    {
        t.FindPropertyRelative("prefab").objectReferenceValue = prefab;
        t.FindPropertyRelative("spawnY").floatValue = y;
        t.FindPropertyRelative("allowGroups").boolValue = groups;
    }

    static void Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }
}
