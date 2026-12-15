using UnityEngine;

// Mueve el suelo a la velocidad del mundo. El sprite del piso contiene varias
// repeticiones idénticas del mismo tramo, así que al llegar al límite basta con
// adelantarlo UN tramo exacto: visualmente es idéntico y no se ve el salto.
// (Antes volvía a la posición inicial, que con color plano no se notaba pero con
//  textura daría un brinco evidente.)
public class GroundScroller : MonoBehaviour
{
    [SerializeField] private float anchoTramo = 4.966f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        transform.Translate(Vector3.left * ObstacleSpawner.Speed * Time.deltaTime);

        if (transform.position.x < startPosition.x - anchoTramo)
            transform.position += Vector3.right * anchoTramo;
    }
}
