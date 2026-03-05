using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HasSobrevivido : MonoBehaviour
{
    public GameObject PanelSobrevivido;
    public GameObject PanelFundido;
    public AudioSource audioFinal;
    public float duracionAnimacion = 6f;
    public Lobo Lobo;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Jugador"))
        {
            StartCoroutine(SecuenciaCompleta(other.gameObject));
        }
    }

    IEnumerator SecuenciaCompleta(GameObject jugador)
    {
        PanelFundido.SetActive(true);

        float tiempoAnticipacion = 0.5f;

        if (audioFinal != null)
        {
            float tiempoTranscurrido = 0f;
            float volumenInicial = audioFinal.volume;

            while (tiempoTranscurrido < duracionAnimacion)
            {
                tiempoTranscurrido += Time.unscaledDeltaTime;
                float progreso = tiempoTranscurrido / duracionAnimacion;

                audioFinal.volume = Mathf.Lerp(volumenInicial, 0f, progreso);

                if (tiempoTranscurrido >= duracionAnimacion - tiempoAnticipacion && !PanelSobrevivido.activeSelf)
                {
                    PanelSobrevivido.SetActive(true);
                    Lobo.AudioLobo.Stop();
                }

                yield return null;
            }

            audioFinal.volume = 0f;
        }

        yield return new WaitForSecondsRealtime(duracionAnimacion);

        Time.timeScale = 0f;
        PanelFundido.SetActive(false);

    }
}
