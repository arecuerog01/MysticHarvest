using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    public float velocidad = 5f;

    [Header("Conexión UI")]
    public JoystickMovil joystick;

    // --- NUEVO 1: Creamos el hueco para el cerebro de las animaciones ---
    private Animator anim;

    void Start()
    {
        // --- NUEVO 2: Le decimos que busque el Animator de tu granjero ---
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // --- MOVIMIENTO HÍBRIDO (Móvil + PC) ---
        Vector2 direccion = Vector2.zero;

        // 1. Leemos el joystick virtual
        if (joystick != null)
        {
            direccion = joystick.direccionEntrada;
        }

        // 2. Si el joystick no se mueve, leemos el teclado (WASD/Flechas)
        if (direccion == Vector2.zero)
        {
            float inputX = Input.GetAxisRaw("Horizontal");
            float inputY = Input.GetAxisRaw("Vertical");
            direccion = new Vector2(inputX, inputY).normalized;
        }

        // Movemos al jugador
        transform.Translate(direccion * velocidad * Time.deltaTime);


        // --- NUEVO 3: CONTROL DE ANIMACIÓN ---
        // Si la dirección NO es cero (es decir, estamos tocando el joystick o teclado)
        if (direccion != Vector2.zero)
        {
            anim.SetBool("estaCaminando", true); // Encendemos la animación de caminar
        }
        else
        {
            anim.SetBool("estaCaminando", false); // Apagamos la animación de caminar
        }
    }
}