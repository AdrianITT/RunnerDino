using UnityEngine;
using UnityEngine.UI;

// Vida de una gota de sudor. Va aparte porque cada gota lleva su propia velocidad.
public class GotaSudor : MonoBehaviour
{
    private const float Gravedad = -900f;
    private const float Vida = 0.9f;

    private RectTransform rt;
    private Image img;
    private Vector2 vel;
    private float edad;

    public void Lanzar(Vector2 velocidad)
    {
        rt = (RectTransform)transform;
        img = GetComponent<Image>();
        vel = velocidad;
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        edad += dt;
        vel.y += Gravedad * dt;
        rt.anchoredPosition += vel * dt;

        var c = img.color;
        c.a = 1f - Mathf.Clamp01((edad - Vida * 0.5f) / (Vida * 0.5f));
        img.color = c;

        if (edad >= Vida) Destroy(gameObject);
    }
}
