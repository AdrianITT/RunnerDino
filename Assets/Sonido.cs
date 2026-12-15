using UnityEngine;

// Todo el audio del juego pasa por aquí. Va en un objeto "Sonido" de la escena con los
// clips puestos en el inspector; sobrevive a las recargas (cada partida recarga la escena)
// para que la música no se corte, y la copia que trae cada recarga se destruye sola.
//
// Un hueco sin clip simplemente no suena: el juego funciona igual sin audio, y meter los
// archivos es solo arrastrarlos a su campo.
public class Sonido : MonoBehaviour
{
    public enum Efecto
    {
        Salto, Agacharse, Choque, Pepto, Taco, Charco, PisoMojado,
        Victoria, SeLaHizo, Tripa, Boton
    }

    [Header("Efectos (vacío = no suena)")]
    [SerializeField] private AudioClip salto;
    [SerializeField] private AudioClip agacharse;
    [SerializeField] private AudioClip choque;
    [SerializeField] private AudioClip pepto;
    [SerializeField] private AudioClip taco;
    [SerializeField] private AudioClip charco;
    [SerializeField] private AudioClip pisoMojado;
    [SerializeField] private AudioClip victoria;
    [SerializeField] private AudioClip seLaHizo;
    [Tooltip("La panza que ruge cuando la barra baja del 25 %")]
    [SerializeField] private AudioClip tripa;
    [SerializeField] private AudioClip boton;

    [Header("Música (vacío = silencio)")]
    [SerializeField] private AudioClip musicaMenu;
    [SerializeField] private AudioClip musicaJuego;

    [Tooltip("Variación aleatoria de tono en los efectos que se repiten mucho (salto), " +
             "para que no suenen a la misma grabación cien veces")]
    [SerializeField] private float variacionTono = 0.06f;

    const string ClaveMusica = "RD_vol_musica";
    const string ClaveEfectos = "RD_vol_efectos";

    private static Sonido inst;
    private AudioSource fuenteEfectos, fuenteMusica;

    public static float VolumenMusica
    {
        get => PlayerPrefs.GetFloat(ClaveMusica, 0.7f);
        set
        {
            PlayerPrefs.SetFloat(ClaveMusica, Mathf.Clamp01(value));
            if (inst != null) inst.fuenteMusica.volume = VolumenMusica;
        }
    }

    public static float VolumenEfectos
    {
        get => PlayerPrefs.GetFloat(ClaveEfectos, 1f);
        set => PlayerPrefs.SetFloat(ClaveEfectos, Mathf.Clamp01(value));
    }

    public static void Guardar() => PlayerPrefs.Save();

    void Awake()
    {
        if (inst != null && inst != this) { Destroy(gameObject); return; }
        inst = this;
        DontDestroyOnLoad(gameObject);

        fuenteEfectos = gameObject.AddComponent<AudioSource>();
        fuenteEfectos.playOnAwake = false;
        fuenteMusica = gameObject.AddComponent<AudioSource>();
        fuenteMusica.playOnAwake = false;
        fuenteMusica.loop = true;
        fuenteMusica.volume = VolumenMusica;
        // Los efectos y la música siguen sonando con el juego en pausa (menú, final):
        // el botón del menú se pulsa con timeScale 0
        fuenteEfectos.ignoreListenerPause = true;
        fuenteMusica.ignoreListenerPause = true;
    }

    void Start() => ElegirMusica();

    void OnEnable() => UnityEngine.SceneManagement.SceneManager.sceneLoaded += AlCargar;
    void OnDisable() => UnityEngine.SceneManagement.SceneManager.sceneLoaded -= AlCargar;
    private void AlCargar(UnityEngine.SceneManagement.Scene s, UnityEngine.SceneManagement.LoadSceneMode m)
    {
        if (inst == this) ElegirMusica();
    }

    // Menú o partida. Si ya suena la que toca, no se reinicia: "otra vez" no corta la música.
    private void ElegirMusica()
    {
        var clip = NivelElegido.Actual == null ? musicaMenu : musicaJuego;
        if (fuenteMusica.clip == clip && fuenteMusica.isPlaying) return;
        fuenteMusica.clip = clip;
        if (clip != null) fuenteMusica.Play(); else fuenteMusica.Stop();
    }

    public static void Tocar(Efecto e)
    {
        if (inst == null) return;
        var clip = inst.Clip(e);
        if (clip == null) return;
        var f = inst.fuenteEfectos;
        f.pitch = e == Efecto.Salto ? 1f + Random.Range(-inst.variacionTono, inst.variacionTono) : 1f;
        f.PlayOneShot(clip, VolumenEfectos);
    }

    private AudioClip Clip(Efecto e)
    {
        switch (e)
        {
            case Efecto.Salto: return salto;
            case Efecto.Agacharse: return agacharse;
            case Efecto.Choque: return choque;
            case Efecto.Pepto: return pepto;
            case Efecto.Taco: return taco;
            case Efecto.Charco: return charco;
            case Efecto.PisoMojado: return pisoMojado;
            case Efecto.Victoria: return victoria;
            case Efecto.SeLaHizo: return seLaHizo;
            case Efecto.Tripa: return tripa;
            case Efecto.Boton: return boton;
        }
        return null;
    }
}
