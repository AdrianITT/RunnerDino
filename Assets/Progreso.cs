using UnityEngine;

// Lo único que el juego recuerda entre partidas: hasta qué nivel llegó el jugador y su
// mejor tiempo en cada uno. Todo pasa por aquí para que las claves de PlayerPrefs no
// queden repartidas por el código (antes había una sola clave global, "MejorTiempo",
// que se sobreescribía con cualquier nivel).
//
// También guarda la mejor marca de estrellas por nivel (ver EstrellasGuardadas).
public static class Progreso
{
    const string ClaveTiempo = "RD_tiempo_";      // + número de nivel
    const string ClaveDesbloqueado = "RD_desbloqueado";
    const string ClaveIntro = "RD_intro_vista";

    const string ClaveInfinito = "RD_infinito_mejor";

    // Modo infinito: el récord es la mayor distancia, aparte del progreso de la campaña
    public static float MejorDistancia => PlayerPrefs.GetFloat(ClaveInfinito, 0f);

    // Devuelve true si es nuevo récord
    public static bool GuardarDistancia(float metros)
    {
        if (metros <= MejorDistancia) return false;
        PlayerPrefs.SetFloat(ClaveInfinito, metros);
        PlayerPrefs.Save();
        return true;
    }

    const string ClaveTutorial = "RD_tutorial_visto";

    // El tutorial del nivel 1 sale hasta que se completa una vez (si mueres a medias, vuelve)
    public static bool TutorialVisto
    {
        get => PlayerPrefs.GetInt(ClaveTutorial, 0) == 1;
        set { PlayerPrefs.SetInt(ClaveTutorial, value ? 1 : 0); PlayerPrefs.Save(); }
    }

    // La intro sale sola solo la primera vez; luego se ve desde el botón HISTORIA
    public static bool IntroVista
    {
        get => PlayerPrefs.GetInt(ClaveIntro, 0) == 1;
        set { PlayerPrefs.SetInt(ClaveIntro, value ? 1 : 0); PlayerPrefs.Save(); }
    }

    // El 1 está siempre abierto
    public static int MaxDesbloqueado => Mathf.Max(1, PlayerPrefs.GetInt(ClaveDesbloqueado, 1));

    public static bool EstaDesbloqueado(int numero) => numero <= MaxDesbloqueado;

    // 0 = nunca lo ha ganado. Solo se guarda tiempo si se gana.
    public static float MejorTiempo(int numero) => PlayerPrefs.GetFloat(ClaveTiempo + numero, 0f);

    public static bool Ganado(int numero) => MejorTiempo(numero) > 0f;

    // Devuelve true si el tiempo es nuevo récord de ESE nivel
    public static bool GuardarVictoria(int numero, float tiempo)
    {
        float antes = MejorTiempo(numero);
        bool nuevo = antes <= 0f || tiempo < antes;
        if (nuevo) PlayerPrefs.SetFloat(ClaveTiempo + numero, tiempo);

        // Desbloqueo lineal: ganar el nivel n abre el n+1
        if (numero + 1 > MaxDesbloqueado)
            PlayerPrefs.SetInt(ClaveDesbloqueado, numero + 1);

        PlayerPrefs.Save();
        return nuevo;
    }

    // Tres estrellas independientes (D17): llegar, RÁPIDO y AGUANTE.
    // Antes eran solo por tiempo, y en los niveles sin charco ni piso mojado todos tardan
    // lo mismo: no había forma de repartirlas. La barra mide lo otro que el jugador hace
    // bien o mal: esquivar tacos y coger el Pepto.
    public static bool EsRapido(NivelData nivel, float tiempo) =>
        nivel != null && tiempo > 0f && tiempo <= nivel.TiempoNeutro * nivel.margenRapido;

    public static bool Aguanto(NivelData nivel, float barra) =>
        nivel != null && barra >= nivel.barraEstrella;

    public static int Estrellas(NivelData nivel, float tiempo, float barra)
    {
        if (nivel == null || tiempo <= 0f) return 0;
        return 1 + (EsRapido(nivel, tiempo) ? 1 : 0) + (Aguanto(nivel, barra) ? 1 : 0);
    }

    // Ahora SÍ se guardan: dependen del tiempo y de la barra de la MISMA partida, y el
    // mejor tiempo solo no basta para recalcularlas. Se guarda la mejor marca de estrellas.
    const string ClaveEstrellas = "RD_estrellas_";   // + número de nivel

    public static int EstrellasGuardadas(NivelData nivel)
    {
        if (nivel == null) return 0;
        return PlayerPrefs.GetInt(ClaveEstrellas + nivel.numero, 0);
    }

    public static void GuardarEstrellas(NivelData nivel, int estrellas)
    {
        if (nivel == null || estrellas <= EstrellasGuardadas(nivel)) return;
        PlayerPrefs.SetInt(ClaveEstrellas + nivel.numero, estrellas);
        PlayerPrefs.Save();
    }

    // Para pruebas y para un botón de "borrar progreso"
    public static void Borrar(int hastaNivel = 30)
    {
        for (int i = 1; i <= hastaNivel; i++)
        {
            PlayerPrefs.DeleteKey(ClaveTiempo + i);
            PlayerPrefs.DeleteKey(ClaveEstrellas + i);
        }
        PlayerPrefs.DeleteKey(ClaveDesbloqueado);
        PlayerPrefs.DeleteKey(ClaveIntro);
        PlayerPrefs.DeleteKey(ClaveInfinito);
        PlayerPrefs.DeleteKey(ClaveTutorial);
        PlayerPrefs.DeleteKey("MejorTiempo");     // la clave global vieja
        PlayerPrefs.Save();
    }
}
