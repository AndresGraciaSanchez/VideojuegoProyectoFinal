using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LuzJugador : MonoBehaviour
{
    public Light luz;
    public float intensidadInicial = 5f;
    public float velocidadReduccion = 0.5f;
    public bool ActivarReducirLuz = false;
    public GameObject panelMuerte;
    private PanelMuerte panelMuerteScript;
    private Vector3 posicionInicialJugador = new Vector3(0f, 2f, 0f);
    private CharacterController characterController;
    private CamaraJugador camaraJugador;
    public Lobo lobo;
    public GameObject PanelVida;
    public Image imagenVida;
    public Sprite imagenIntensidadAlta;
    public Sprite imagenIntensidadMedia;
    public Sprite imagenIntensidadBaja;
    public Madera madera;

    private bool audioFinalizado = false;
    void Start()
    {
        ActivarReducirLuz = false;

        luz = GetComponent<Light>();
        luz.intensity = intensidadInicial;

        panelMuerte.SetActive(false);
        panelMuerteScript = panelMuerte.GetComponent<PanelMuerte>();

        if (transform.parent != null)
        {
            characterController = transform.parent.GetComponent<CharacterController>();
            camaraJugador = FindObjectOfType<CamaraJugador>();
        }

    }

    void Update()
    {
        if (ActivarReducirLuz)
        {
            PanelVida.SetActive(true);
            luz.intensity -= velocidadReduccion * Time.deltaTime;
            if (luz.intensity > 1)
            {
                imagenVida.sprite = imagenIntensidadAlta;
            }
            if (luz.intensity <= 1.5)
            {
                imagenVida.sprite = imagenIntensidadMedia;
            }
            if (luz.intensity <= 0.5)
            {
                imagenVida.sprite = imagenIntensidadBaja;
            }
            if (luz.intensity <= 0)
            {
                imagenVida.sprite = imagenIntensidadBaja;
                luz.intensity = 0;
                PanelVida.SetActive(false);
                Morir();
                audioFinalizado = true;
            }
        }
    }

    public void RecargarLuz()
    {
        if (panelMuerteScript.ReintentarPulsado)
        {
            if (characterController != null)
            {
                characterController.enabled = false;
                transform.parent.position = posicionInicialJugador;
                characterController.enabled = true;

                if (camaraJugador != null)
                {
                    camaraJugador.ResetearCamara();
                }
            }
            else
            {
                transform.parent.position = posicionInicialJugador;
            }

            luz.intensity = intensidadInicial;
            lobo.resetearLobo();
            panelMuerteScript.ReintentarPulsado = false;
        }

        if (luz.intensity > 0 && ActivarReducirLuz)
        {
            luz.intensity = intensidadInicial;
        }
    }

    public void Morir()
    {
        if (panelMuerte != null)
        {
            Time.timeScale = 0f;
            panelMuerte.SetActive(true);
            if (!audioFinalizado)
            {
                lobo.AudioLobo.Stop();
            }

        }
    }
}