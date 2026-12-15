using UnityEngine;

// Un tramo corto de obstáculos, diseñado y validado a mano.
// El nivel encadena patrones al azar en vez de soltar obstáculos sueltos, que es lo
// que producía combinaciones imposibles (medido: el bot ganaba 1 de 3 partidas).
//
// Las ALTURAS no van aquí: salen del catálogo del spawner, que las calcula de la
// geometría de la escena y son iguales en todos los niveles. Aquí solo se dice QUÉ
// obstáculo y A CUÁNTOS METROS del inicio del tramo.
[CreateAssetMenu(fileName = "Patron_00", menuName = "RunnerDino/Patron")]
public class PatronData : ScriptableObject
{
    [System.Serializable]
    public class Entrada
    {
        public GameObject prefab;
        [Tooltip("Metros desde el inicio del tramo")]
        public float offsetX;
    }

    public string titulo = "";

    [Range(1, 5)]
    [Tooltip("1 = introductorio, 5 = para el tramo final. El nivel elige su rango.")]
    public int dificultad = 1;

    public Entrada[] entradas;

    // Dónde acaba el tramo: lo usa el spawner para no encimar el siguiente
    public float Largo
    {
        get
        {
            float m = 0f;
            if (entradas != null)
                foreach (var e in entradas)
                    if (e != null && e.offsetX > m) m = e.offsetX;
            return m;
        }
    }
}
