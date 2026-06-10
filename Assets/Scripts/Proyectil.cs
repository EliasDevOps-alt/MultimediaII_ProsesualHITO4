using UnityEngine;

public class Proyectil : MonoBehaviour
{
    [Header("Configuración")]
    public float velocidad = 12f;
    public float tiempoVida = 3f; // La bala durará 3 segundos exactos en la pantalla

    private Rigidbody2D rb2D;

    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();

        // Se destruirá SOLAMENTE cuando pasen los 3 segundos
        Destroy(gameObject, tiempoVida);
    }

    void FixedUpdate()
    {
        // Movimiento constante en línea recta hacia donde mira el personaje
        rb2D.linearVelocity = transform.right * velocidad;
    }
}