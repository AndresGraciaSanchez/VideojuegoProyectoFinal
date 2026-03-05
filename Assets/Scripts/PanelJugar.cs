using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelJugar : MonoBehaviour
{
    public Button BotonJugar;
    public GameObject PanelNegro;

    public GameObject PanelFundido;
    public GameObject PanelFundidoReves;
    public float duracionAnimacion = 4f;
    public GameObject PanelPanelJugar;
    private AudioSource audioSourcePanelJugar;

    public ALoDesconocido aLoDesconocido;


    void Start()
    {
        audioSourcePanelJugar = PanelPanelJugar.GetComponent<AudioSource>();
        Time.timeScale = 0f;
        BotonJugar.onClick.AddListener(Jugar);
    }

    void Jugar()
    {
        StartCoroutine(SecuenciaCompleta());
    }

    IEnumerator SecuenciaCompleta()
    {
        PanelFundido.transform.SetAsLastSibling();
        PanelFundido.SetActive(true);

        if (audioSourcePanelJugar != null)
        {
            float tiempoTranscurrido = 0f;
            float volumenInicial = audioSourcePanelJugar.volume;

            while (tiempoTranscurrido < duracionAnimacion)
            {
                tiempoTranscurrido += Time.unscaledDeltaTime;
                float progreso = tiempoTranscurrido / duracionAnimacion;

                audioSourcePanelJugar.volume = Mathf.Lerp(volumenInicial, 0f, progreso);

                yield return null;
            }

            audioSourcePanelJugar.volume = 0f;
        }

        PanelPanelJugar.SetActive(false);

        aLoDesconocido.audioSourceDesconocido.Play();

        PanelFundidoReves.transform.SetAsLastSibling();
        PanelFundidoReves.SetActive(true);

        PanelNegro.SetActive(false);
        PanelFundido.SetActive(false);

        Time.timeScale = 1f;

        yield return new WaitForSecondsRealtime(duracionAnimacion);

        PanelFundidoReves.SetActive(false);
    }
}
