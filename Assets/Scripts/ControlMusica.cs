using UnityEngine;
using UnityEngine.UI;

public class ControladorMusica : MonoBehaviour
{
    public AudioSource musicaNivel;
    public AudioClip cancionNivel;
    public Slider sliderVolumen;

    public Button botonSilenciar;
    public Sprite spriteActivado;
    public Sprite spriteSilenciado;

    private bool estaSilenciado = false;
    private bool estaPausado = false;
    private float volumenGuardado = 1f;

    void Awake()
    {
        // Lee la configuración guardada antes de que inicie el primer fotograma
        volumenGuardado = PlayerPrefs.GetFloat("VolumenMusica", 1f);
        estaSilenciado = PlayerPrefs.GetInt("MusicaMuteada", 0) == 1;

        AudioListener.volume = estaSilenciado ? 0f : volumenGuardado;

        if (musicaNivel != null)
        {
            if (cancionNivel != null)
            {
                musicaNivel.clip = cancionNivel;
            }

            musicaNivel.volume = volumenGuardado;
            musicaNivel.mute = estaSilenciado;
            musicaNivel.loop = true;
        }
    }

    void Start()
    {
        if (sliderVolumen != null)
        {
            // Coloca la barra en su posición sin disparar eventos prematuros
            sliderVolumen.SetValueWithoutNotify(volumenGuardado);
            sliderVolumen.onValueChanged.RemoveListener(CambiarVolumen);
            sliderVolumen.onValueChanged.AddListener(CambiarVolumen);
        }

        if (musicaNivel != null && !musicaNivel.isPlaying)
        {
            musicaNivel.Play();
        }

        AudioListener.volume = estaSilenciado ? 0f : volumenGuardado;
        ActualizarSpriteBoton();
    }

    public void CambiarVolumen(float valor)
    {
        volumenGuardado = valor;
        PlayerPrefs.SetFloat("VolumenMusica", volumenGuardado);
        PlayerPrefs.Save();

        if (!estaSilenciado)
        {
            if (musicaNivel != null)
            {
                musicaNivel.volume = volumenGuardado;
                if (!musicaNivel.isPlaying) musicaNivel.Play();
            }
            AudioListener.volume = volumenGuardado;
        }
    }

    public void AlternarSilencio()
    {
        estaSilenciado = !estaSilenciado;
        PlayerPrefs.SetInt("MusicaMuteada", estaSilenciado ? 1 : 0);
        PlayerPrefs.Save();

        if (musicaNivel != null)
        {
            musicaNivel.mute = estaSilenciado;
            musicaNivel.volume = volumenGuardado;
        }

        AudioListener.volume = estaSilenciado ? 0f : volumenGuardado;
        ActualizarSpriteBoton();
    }

    private void ActualizarSpriteBoton()
    {
        if (botonSilenciar != null)
        {
            Image imagenBoton = botonSilenciar.GetComponent<Image>();
            if (imagenBoton != null)
            {
                imagenBoton.sprite = estaSilenciado ? spriteSilenciado : spriteActivado;
            }
        }
    }

    public void PausarReanudarMusica()
    {
        if (musicaNivel != null)
        {
            estaPausado = !estaPausado;

            if (estaPausado)
            {
                musicaNivel.Pause();
            }
            else
            {
                musicaNivel.UnPause();
            }
        }
    }
}