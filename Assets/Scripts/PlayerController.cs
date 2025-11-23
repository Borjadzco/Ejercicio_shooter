using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;
    public float gravedad = -9.81f;

    [Header("Salto")]
    public float alturaSalto = 2f;

    [Header("Disparo")]
    public Transform puntoDisparo;
    public GameObject balaPrefab;
    public float fuerzaBala = 20f;

    [Header("Cámara")]
    public Transform camara;
    public float sensibilidad = 2f;
    public float rangoVertical = 50f;

    private CharacterController controller;
    private Vector2 inputMovimiento;
    private Vector2 inputRaton;
    private Vector3 velocidadVertical;
    private float rotacionVertical = 0f;
    private bool saltoPulsado = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Bloquear y ocultar el cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        GestionaMovimiento();
        GestionaRotacion();
        GestionaSalto();
    }

    // Método para gestionar el movimiento del jugador
    void GestionaMovimiento()
    {
        // Transformar dirección local a coordenadas del mundo
        Vector3 direccion = transform.TransformDirection(new Vector3(inputMovimiento.x, 0, inputMovimiento.y));

        // Mover al jugador
        controller.Move(direccion * velocidad * Time.deltaTime);

        // Aplicar gravedad
        velocidadVertical.y += gravedad * Time.deltaTime;
        controller.Move(velocidadVertical * Time.deltaTime);
    }

    // Método para gestionar la rotación del jugador y la cámara
    void GestionaRotacion()
    {
        // Rotación horizontal del jugador (izquierda/derecha)
        float rotacionHorizontal = inputRaton.x * sensibilidad;
        transform.Rotate(0, rotacionHorizontal, 0);

        // Forzar que solo rote en el eje Y (mantener erguido)
        Vector3 rotacionActual = transform.rotation.eulerAngles;
        transform.rotation = Quaternion.Euler(0, rotacionActual.y, 0);

        // Rotación vertical de la cámara (arriba/abajo)
        rotacionVertical -= inputRaton.y * sensibilidad;
        rotacionVertical = Mathf.Clamp(rotacionVertical, -rangoVertical, rangoVertical);

        if (camara != null)
        {
            camara.localRotation = Quaternion.Euler(rotacionVertical, 0, 0);
        }
    }

    // Método llamado por Player Input cuando se mueve
    public void OnMove(InputValue input)
    {
        inputMovimiento = input.Get<Vector2>();
    }

    // Método llamado por Player Input cuando se mueve el ratón
    public void OnLook(InputValue input)
    {
        inputRaton = input.Get<Vector2>();
    }

    // Método para gestionar el salto
    void GestionaSalto()
    {
        // Comprobar si el jugador está en el suelo
        if (controller.isGrounded)
        {
            // Reinicializar la velocidad vertical si estamos en el suelo
            velocidadVertical.y = 0f;

            // Si hemos pulsado el botón de salto
            if (saltoPulsado)
            {
                // Calcular la velocidad del salto usando la fórmula física
                velocidadVertical.y = Mathf.Sqrt(alturaSalto * -2f * gravedad);
                saltoPulsado = false;
            }
        }
    }

    // Método llamado por Player Input cuando se pulsa salto
    public void OnJump(InputValue input)
    {
        // Solo permitir saltar si no estamos ya saltando (velocidad Y es 0)
        if (velocidadVertical.y == 0)
        {
            saltoPulsado = true;
        }
    }

    // Método llamado por Player Input cuando se dispara (click izquierdo)
    public void OnAttack(InputValue input)
    {
        Disparar();
    }

    // Método para gestionar el disparo
    void Disparar()
    {
        if (balaPrefab != null && puntoDisparo != null)
        {
            // Instanciar la bala en el punto de disparo
            GameObject bala = Instantiate(balaPrefab, puntoDisparo.position, puntoDisparo.rotation);

            // Obtener el Rigidbody de la bala y aplicarle fuerza
            Rigidbody rb = bala.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(puntoDisparo.forward * fuerzaBala, ForceMode.Impulse);
            }
        }
    }
}