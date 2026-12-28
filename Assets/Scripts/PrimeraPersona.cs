using UnityEngine;
using UnityEngine.InputSystem;

// Locomoción: caminar en primera persona con WASD / flechas y mirar con el ratón.
// Va en el objeto "Jugador". La cámara debe ser hija de ese objeto.
[RequireComponent(typeof(CharacterController))]
public class PrimeraPersona : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 3f;
    public float velocidadCorrer = 6f;            // metros por segundo
    public float gravedad = -9.81f;

    [Header("Mirada")]
    public Transform camara;
    public float sensibilidad = 0.1f;       // grados por píxel de ratón
    public float anguloMaximo = 80f;        // límite al mirar arriba y abajo

    private CharacterController controlador;
    private InputAction accionMover;
    private InputAction accionMirar;
    private float inclinacion;
    private float velocidadVertical;

    void Start()
    {
        controlador = GetComponent<CharacterController>();
        if (camara == null)
        {
            Camera hija = GetComponentInChildren<Camera>();
            if (hija != null) camara = hija.transform;
        }

        // Mismas acciones que en los ejemplos de clase (InputSystem_Actions)
        if (InputSystem.actions != null)
        {
            accionMover = InputSystem.actions.FindAction("Player/Move");
            accionMirar = InputSystem.actions.FindAction("Player/Look");
        }

        if (camara == null || accionMover == null || accionMirar == null)
        {
            Debug.LogError("PrimeraPersona: falta la cámara hija o las acciones Player/Move y Player/Look.");
            enabled = false;
        }
    }

    void Update()
    {
        GestionarCursor();
        Mirar();
        Caminar();
    }

    // El navegador solo permite capturar el ratón después de un clic
    void GestionarCursor()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            Cursor.lockState = CursorLockMode.Locked;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Cursor.lockState = CursorLockMode.None;
    }

    void Mirar()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;

        // El ratón ya da el desplazamiento por fotograma: no se multiplica por deltaTime
        Vector2 giro = accionMirar.ReadValue<Vector2>() * sensibilidad;

        transform.Rotate(0f, giro.x, 0f);   // izquierda y derecha: gira el cuerpo
        inclinacion = Mathf.Clamp(inclinacion - giro.y, -anguloMaximo, anguloMaximo);
        camara.localRotation = Quaternion.Euler(inclinacion, 0f, 0f);   // arriba y abajo: solo la cámara
    }

    void Caminar()
    {
        Vector2 entrada = accionMover.ReadValue<Vector2>();

        // Se camina por el suelo (X y Z), en la dirección a la que mira el jugador
        Vector3 direccion = transform.right * entrada.x + transform.forward * entrada.y;
        direccion = Vector3.ClampMagnitude(direccion, 1f);   // la diagonal no va más rápido

        if (controlador.isGrounded && velocidadVertical < 0f)
            velocidadVertical = -2f;        // lo mantiene pegado al suelo
        velocidadVertical += gravedad * Time.deltaTime;

        bool corriendo = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
        float velocidadActual = corriendo ? velocidadCorrer : velocidad;
        Vector3 movimiento = direccion * velocidadActual + Vector3.up * velocidadVertical;
        controlador.Move(movimiento * Time.deltaTime);   // Move ya resuelve los choques
    }
}
