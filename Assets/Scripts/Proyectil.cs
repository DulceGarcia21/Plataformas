using UnityEngine;

public class Proyectil : MonoBehaviour
{
    [SerializeField] private float velocidad = 8.0f;
    [SerializeField] private float tiempoMaximoVida = 3.0f; // Seguro adicional por si no sale de cámara
    public int direccion = 1;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        // Seguro de vida: si por alguna razón se queda atrapado dentro de la pantalla, desaparece solo
        Destroy(gameObject, tiempoMaximoVida);

        // Si va a la izquierda (2), volteamos el sprite horizontalmente
        if (direccion == 2 && spriteRenderer != null)
        {
            spriteRenderer.flipX = true;
        }
    }

    void FixedUpdate()
    {
        if (direccion == 1)
        { // Derecha
            transform.position += new Vector3(1, 0, 0) * Time.deltaTime * velocidad;
        }
        else if (direccion == 2)
        { // Izquierda
            transform.position += new Vector3(-1, 0, 0) * Time.deltaTime * velocidad;
        }
    }

    // Se ejecuta automáticamente en cuanto la bola sale por completo de la vista de la cámara
    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("limites"))
        {
            Destroy(gameObject);
        }
        if (collision.CompareTag("enemigo"))
        {
            EnemigoBase enemigo = collision.GetComponent<EnemigoBase>();
            if (enemigo != null)
            {
                enemigo.TomarDanioDistancia(1);
            }
            Destroy(gameObject);
        }
    }
}