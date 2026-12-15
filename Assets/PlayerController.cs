using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float jumpForce = 11f;
    [SerializeField] private float fastFallSpeed = 18f;   // Swipe abajo en el aire
    [SerializeField] private float crouchScale = 0.5f;    // Altura al agacharse
    [SerializeField] private float crouchDuration = 0.7f; // Cuánto dura el agachado del swipe
    [SerializeField] private float swipeThreshold = 60f;  // Píxeles para contar como swipe
    [SerializeField] private float jumpBufferTime = 0.12f; // Recordar el toque si aún no se puede saltar
    [SerializeField] private float coyoteTime = 0.10f;     // El suelo sigue valiendo un poco tras despegarse

    private Rigidbody2D rb;
    private Collider2D col;
    private ContactFilter2D groundFilter;
    private Vector3 normalScale;
    private bool isAlive = true;
    private bool hasWon = false;
    private bool isCrouching = false;
    private float crouchTimer = 0f;

    // Detección de techo: se mide en el momento, sin contador.
    // Un contador de entradas/salidas se desincroniza y deja el salto muerto para siempre.
    private ContactFilter2D ceilingFilter;
    private readonly List<Collider2D> ceilingHits = new List<Collider2D>();

    // El salto no se ejecuta en el momento del toque: se apunta y se intenta cada frame.
    // Antes, `if (!IsGrounded()) return` tiraba el toque en silencio, y IsGrounded se
    // vuelve falso justo al salir de un andamio (StandUp sube al jugador 0.22 u) y a
    // ratos estando quieto (GroundScroller mueve el suelo y los contactos parpadean).
    private float jumpBufferedUntil = -1f;
    private float coyoteUntil = -1f;

    // Touch: se decide al soltar (tap = salto) o al deslizar (swipe abajo = agacharse)
    private Vector2 touchStart;
    private bool touchSwiped = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        normalScale = transform.localScale;
        rb.freezeRotation = true;
        // Solo cuenta como suelo lo que empuja hacia arriba
        groundFilter.SetNormalAngle(45f, 135f);
        // Los obstáculos son triggers, así que hay que incluirlos a mano
        ceilingFilter = ContactFilter2D.noFilter;
        ceilingFilter.useTriggers = true;
    }

    void Update()
    {
        if (!isAlive || hasWon) return;
        // En pausa el tiempo está a 0 pero Update sigue: un toque se quedaría guardado y
        // saltaría solo al continuar
        // Lo mismo mientras la grúa lo lleva colgando: no hay control
        if (Pausa.Activa || Escenario.GruaActiva) { touchSobreBoton = true; return; }

        if (IsGrounded()) coyoteUntil = Time.time + coyoteTime;

        HandleKeyboard();
        HandleTouch();
        TryJump();

        if (isCrouching)
        {
            bool holdingKey = Keyboard.current != null &&
                              (Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed);
            // En el móvil, lo mismo que mantener la flecha: deslizar hacia abajo y NO soltar
            // el dedo. Sin esto el agachado del táctil duraba 0.7 s fijos y no había forma
            // de alargarlo en un tramo de techos seguidos.
            bool holdingTouch = touchSwiped && Pointer.current != null && Pointer.current.press.isPressed;
            crouchTimer -= Time.deltaTime;
            // No levantarse debajo de un andamio: sería muerte segura
            if (crouchTimer <= 0f && !holdingKey && !holdingTouch && !CeilingAbove()) StandUp();
        }
    }

    private void HandleKeyboard()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.spaceKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame)
            RequestJump();
        if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame)
            Crouch();
    }

    private void HandleTouch()
    {
        // Pointer cubre touch en móvil y mouse en el editor
        var pointer = Pointer.current;
        if (pointer == null) return;

        if (pointer.press.wasPressedThisFrame)
        {
            touchStart = pointer.position.ReadValue();
            touchSwiped = false;
            // Un toque que empieza sobre un botón (la pausa) es para el botón, no un salto
            touchSobreBoton = SobreBoton(touchStart);
        }
        if (touchSobreBoton)
        {
            if (pointer.press.wasReleasedThisFrame) touchSobreBoton = false;
            return;
        }
        if (pointer.press.isPressed && !touchSwiped && !pointer.press.wasPressedThisFrame)
        {
            if (touchStart.y - pointer.position.ReadValue().y > swipeThreshold)
            {
                touchSwiped = true;
                Crouch();
            }
        }

        if (pointer.press.wasReleasedThisFrame && !touchSwiped)
            RequestJump();
    }

    private bool touchSobreBoton;
    private static readonly List<UnityEngine.EventSystems.RaycastResult> hitsUI =
        new List<UnityEngine.EventSystems.RaycastResult>();

    // Solo cuentan los controles (Button, Slider...), no cualquier imagen: los textos y la
    // barra del HUD también reciben rayos, y tocar encima de ellos debe seguir saltando.
    private static bool SobreBoton(Vector2 pos)
    {
        var es = UnityEngine.EventSystems.EventSystem.current;
        if (es == null) return false;
        var datos = new UnityEngine.EventSystems.PointerEventData(es) { position = pos };
        hitsUI.Clear();
        es.RaycastAll(datos, hitsUI);
        foreach (var h in hitsUI)
            if (h.gameObject.GetComponentInParent<UnityEngine.UI.Selectable>() != null) return true;
        return false;
    }

    private bool IsGrounded() => rb.IsTouching(groundFilter);

    // El jugador pidió saltar. Puede que aún no se pueda; se recuerda un instante.
    private void RequestJump() => jumpBufferedUntil = Time.time + jumpBufferTime;

    private void TryJump()
    {
        if (Time.time > jumpBufferedUntil) return;                 // no hay toque pendiente
        if (Time.time > coyoteUntil) return;                       // lleva demasiado en el aire
        if (isCrouching && CeilingAbove()) return;                 // levantarse aquí = morir

        if (isCrouching) StandUp();
        jumpBufferedUntil = -1f;
        coyoteUntil = -1f;                                         // sin doble salto
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        Sonido.Tocar(Sonido.Efecto.Salto);
    }

    private void Crouch()
    {
        crouchTimer = crouchDuration;
        if (!IsGrounded())
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -fastFallSpeed);

        if (isCrouching) return;
        isCrouching = true;
        Sonido.Tocar(Sonido.Efecto.Agacharse);
        // Encoger y bajar para que los pies sigan en el suelo
        float lost = col.bounds.size.y * (1f - crouchScale);
        transform.localScale = new Vector3(normalScale.x, normalScale.y * crouchScale, normalScale.z);
        transform.position += Vector3.down * lost * 0.5f;
    }

    private void StandUp()
    {
        if (!isCrouching) return;
        isCrouching = false;
        float gained = col.bounds.size.y * (1f / crouchScale - 1f);
        transform.localScale = normalScale;
        transform.position += Vector3.up * gained * 0.5f;
    }

    // ¿Hay algo justo en la franja que ocuparía al ponerse de pie?
    // Solo se llama estando agachado, así que no estorba al salto normal.
    private bool CeilingAbove()
    {
        float feet = col.bounds.min.y;
        float yMin = feet + col.bounds.size.y;              // cabeza agachado
        float yMax = feet + col.bounds.size.y / crouchScale; // cabeza de pie
        if (yMax <= yMin) return false;

        var center = new Vector2(col.bounds.center.x, (yMin + yMax) * 0.5f);
        var size = new Vector2(col.bounds.size.x * 0.8f, yMax - yMin);

        int n = Physics2D.OverlapBox(center, size, 0f, ceilingFilter, ceilingHits);
        for (int i = 0; i < n; i++)
            if (ceilingHits[i].CompareTag("Obstacle")) return true;
        return false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isAlive || hasWon) return;

        if (collision.CompareTag("Obstacle"))
            Die();
        else if (collision.CompareTag("Finish"))
            hasWon = true;
    }

    public void Die()
    {
        isAlive = false;
        rb.linearVelocity = Vector2.zero;
        Sonido.Tocar(Sonido.Efecto.Choque);
    }

    // Para que la vista sepa que dibujar, sin exponer nada mas
    public bool IsCrouching() => isCrouching;
    public bool OnGround() => IsGrounded();

    public bool IsAlive() => isAlive;
    public bool HasWon() => hasWon;
}
