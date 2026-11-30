using UnityEngine;

public class FuegoRecolectable : ObjetoRecolectable
{
    [Header("Configuración de Munición")]
    [SerializeField] private int fuegosQueOtorga = 1;

    [Header("Efectos de Sonido")]
    [SerializeField] private AudioClip sonidoRecoger;

    protected override void AplicarEfecto(GameObject jugador)
    {
        CAD ataqueDistancia = jugador.GetComponent<CAD>();
        if (ataqueDistancia != null)
        {
            ataqueDistancia.AgregarFuegos(fuegosQueOtorga);
        }

        if (sonidoRecoger != null)
        {
            GameObject tempAudio = new GameObject("SonidoFuegoTemp");
            tempAudio.transform.position = transform.position;
            AudioSource fuenteTemp = tempAudio.AddComponent<AudioSource>();
            fuenteTemp.clip = sonidoRecoger;
            fuenteTemp.Play();
            Destroy(tempAudio, sonidoRecoger.length);
        }
    }
}