// Qué nivel se va a jugar. Es un static porque sobrevive al recargar la escena, que es
// justo lo que hace falta: elegir nivel RECARGA la escena, y así el spawner lo lee en su
// Start en vez de tener que reconfigurarse a medio arranque.
//
// Vale que sea un static con un ScriptableObject dentro: los SO son assets, no objetos de
// escena, así que la referencia sigue siendo válida después de la recarga.
public static class NivelElegido
{
    // null = no se ha elegido nada todavía, o sea que toca mostrar el menú
    public static NivelData Actual { get; private set; }

    public static void Elegir(NivelData nivel) => Actual = nivel;

    public static void Olvidar() => Actual = null;
}
