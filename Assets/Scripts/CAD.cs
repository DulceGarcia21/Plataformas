using System.Collections; // Necesario para usar Corrutinas
using UnityEngine;

public class CAD : MonoBehaviour
{
    [SerializeField] private GameObject proyectil;
    public float tiempoEntreAtaques = 0.5f;
    [SerializeField] private float retrasoDisparo = 0.2f; // <-- Ajusta aquí cuánto tarda en salir la bola
    public float tiempoSigAtaque;
    private Animator anim;
    public Transform puntoEmision;

    public static bool disparando = false;
    public int dirDisparo = 0;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (tiempoSigAtaque > 0)
        {
            tiempoSigAtaque -= Time.deltaTime;
        }
        else if (disparando)
        {
            disparando = false;
        }

        if (Input.GetButtonDown("Fire2") && tiempoSigAtaque <= 0)
        {
            // 1. Congela la dirección exacta en el momento del clic
            dirDisparo = (MovimientoPlayer.dirAtaque == 2) ? 2 : 1;

            // 2. Posiciona el punto de emisión al instante
            float posX = Mathf.Abs(puntoEmision.localPosition.x);
            puntoEmision.localPosition = new Vector2(dirDisparo == 1 ? posX : -posX, puntoEmision.localPosition.y);

            // 3. Inicia la animación y bloquea el giro
            disparando = true;
            activaCapa("Atacar");
            Dispara();

            // 4. Programa la salida de la bola con el retraso configurado
            StartCoroutine(DispararConRetraso());

            tiempoSigAtaque = tiempoEntreAtaques;
        }
    }

    private IEnumerator DispararConRetraso()
    {
        // Espera el tiempo exacto para empatar con el frame de la animación
        yield return new WaitForSeconds(retrasoDisparo);

        // Crea la bola usando la dirección que quedó guardada al hacer clic
        EmiteProyectil();
    }

    private void Dispara()
    {
        if (dirDisparo == 1)
        {
            anim.SetTrigger("disparaDer");
        }
        else if (dirDisparo == 2)
        {
            anim.SetTrigger("disparaIzq");
        }
    }

    private void EmiteProyectil()
    {
        GameObject nuevoProyectil = Instantiate(proyectil, puntoEmision.position, Quaternion.identity);

        Proyectil scriptProyectil = nuevoProyectil.GetComponent<Proyectil>();
        if (scriptProyectil != null)
        {
            scriptProyectil.direccion = dirDisparo;
        }
    }

    private void OnDrawGizmos()
    {
        if (puntoEmision != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(puntoEmision.position, 0.25f);
        }
    }

    private void activaCapa(string nombre)
    {
        int index = anim.GetLayerIndex(nombre);
        if (index == -1) return;

        for (int i = 0; i < anim.layerCount; i++)
        {
            anim.SetLayerWeight(i, 0);
        }
        anim.SetLayerWeight(index, 1);
    }
}