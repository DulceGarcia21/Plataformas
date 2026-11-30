using System.Collections;
using UnityEngine;

public class CAD : MonoBehaviour
{
    [SerializeField] private GameObject proyectil;
    [SerializeField] private int fuegosIniciales = 0; // Empieza en 0 (puedes cambiarlo en el Inspector para pruebas)
    private int fuegosActuales;

    public float tiempoEntreAtaques = 0.5f;
    [SerializeField] private float retrasoDisparo = 0.35f;
    public float tiempoSigAtaque;
    private Animator anim;
    public Transform puntoEmision;

    public static bool disparando = false;
    public int dirDisparo = 0;

    private SaludPlayer saludPlayer;

    void Start()
    {
        anim = GetComponent<Animator>();
        saludPlayer = GetComponent<SaludPlayer>();
        fuegosActuales = fuegosIniciales;

        if (saludPlayer != null)
        {
            saludPlayer.ActualizarHUD();
        }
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

        // Solo permite disparar si tiene al menos 1 fuego disponible
        if (Input.GetButtonDown("Fire2") && tiempoSigAtaque <= 0 && fuegosActuales > 0)
        {
            // Descuenta 1 fuego y actualiza el contador en pantalla
            fuegosActuales--;
            if (saludPlayer != null)
            {
                saludPlayer.ActualizarHUD();
            }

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

    public void AgregarFuegos(int cantidad)
    {
        fuegosActuales += cantidad;
        if (saludPlayer != null)
        {
            saludPlayer.ActualizarHUD();
        }
    }

    public int GetFuegosActuales() => fuegosActuales;

    private IEnumerator DispararConRetraso()
    {
        yield return new WaitForSeconds(retrasoDisparo);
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