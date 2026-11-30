using UnityEngine;
using UnityEngine.UI;

public class ControladorAudio : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip musicaFondo;
    public Slider sliderVolumen;
    public Button botonMute;
    public Sprite spriteConSonido;
    public Sprite spriteMuteado;

    private bool estaMuteado = false;
    private float volumenGuardado = 1f;

    void Start()
    {
        // 1. Recupera el volumen y el estado de silencio guardados
        volumenGuardado = PlayerPrefs.GetFloat("VolumenMusica", 1f);
        estaMuteado = PlayerPrefs.GetInt("MusicaMuteada", 0) == 1;

        if (audioSource != null)
        {
            if (musicaFondo != null)
            {
                audioSource.clip = musicaFondo;
                audioSource.loop = true;
                audioSource.Play();
            }

            audioSource.volume = volumenGuardado;
            audioSource.mute = estaMuteado;
        }

        // Aplica el volumen global (música + efectos)
        AudioListener.volume = estaMuteado ? 0f : volumenGuardado;

        if (sliderVolumen != null)
        {
            sliderVolumen.value = volumenGuardado;
            sliderVolumen.onValueChanged.AddListener(CambiarVolumen);
        }

        if (botonMute != null)
        {
            botonMute.onClick.AddListener(AlternarMute);
            ActualizarSpriteBoton();
        }
    }

    public void CambiarVolumen(float valor)
    {
        volumenGuardado = valor;
        PlayerPrefs.SetFloat("VolumenMusica", volumenGuardado);
        PlayerPrefs.Save();

        if (!estaMuteado)
        {
            if (audioSource != null) audioSource.volume = volumenGuardado;
            AudioListener.volume = volumenGuardado;
        }
    }

    public void AlternarMute()
    {
        estaMuteado = !estaMuteado;
        PlayerPrefs.SetInt("MusicaMuteada", estaMuteado ? 1 : 0);
        PlayerPrefs.Save();

        if (audioSource != null)
        {
            audioSource.mute = estaMuteado;
            audioSource.volume = volumenGuardado;
        }

        AudioListener.volume = estaMuteado ? 0f : volumenGuardado;
        ActualizarSpriteBoton();
    }

    void ActualizarSpriteBoton()
    {
        if (botonMute != null)
        {
            Image imagenBoton = botonMute.GetComponent<Image>();
            if (imagenBoton != null)
            {
                imagenBoton.sprite = estaMuteado ? spriteMuteado : spriteConSonido;
            }
        }
    }
}