using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidadCaminar = 5f;
    public float velocidadCorrer = 9f;
    private float velocidadActual;
    private float inputMovimiento;
    private bool mirandoDerecha = true;

    [Header("Salto")]
    public float fuerzaSalto = 10f;
    private bool deseaSaltar = false;

    [Header("Detección de Suelo")]
    public Transform controladorSuelo;
    public Vector2 dimensionesCajaSuelo;
    public LayerMask capaSuelo;
    private bool enSuelo;

    [Header("Disparo")]
    public Transform controladorDisparo; // Punto desde donde sale la bala (las manos de Finn)
    public GameObject prefabProyectil; // El objeto de la bala que guardamos abajo

    private Rigidbody2D rb2D;

    private void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        inputMovimiento = Input.GetAxisRaw("Horizontal");

        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            velocidadActual = velocidadCorrer;
        }
        else
        {
            velocidadActual = velocidadCaminar;
        }

        if (Input.GetButtonDown("Jump") && enSuelo)
        {
            deseaSaltar = true;
        }

        // Detectar si presiona el botón de disparo (Clic izquierdo o Ctrl por defecto en Unity)
        if (Input.GetButtonDown("Fire1"))
        {
            Disparar();
        }
    }

    private void FixedUpdate()
    {
        enSuelo = Physics2D.OverlapBox(controladorSuelo.position, dimensionesCajaSuelo, 0f, capaSuelo);
        ProcesarMovimiento();

        if (deseaSaltar)
        {
            ProcesarSalto();
        }
    }

    void ProcesarMovimiento()
    {
        rb2D.linearVelocity = new Vector2(inputMovimiento * velocidadActual, rb2D.linearVelocity.y);
        GestionarOrientacion(inputMovimiento);
    }

    void ProcesarSalto()
    {
        rb2D.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
        deseaSaltar = false;
    }

    void Disparar()
    {
        // Instancia (crea) la bala en la posición del controlador de disparo y con su misma rotación
        Instantiate(prefabProyectil, controladorDisparo.position, controladorDisparo.rotation);
    }

    void GestionarOrientacion(float inputMovimiento)
    {
        if ((mirandoDerecha && inputMovimiento < 0) || (!mirandoDerecha && inputMovimiento > 0))
        {
            mirandoDerecha = !mirandoDerecha;

            // Corregido para rotar el objeto en lugar de usar escala negativa.
            // Esto hace que el punto de disparo (controladorDisparo) también apunte al lado correcto.
            transform.Rotate(0f, 180f, 0f);
        }
    }

    private void OnDrawGizmos()
    {
        if (controladorSuelo != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(controladorSuelo.position, dimensionesCajaSuelo);
        }
    }
}