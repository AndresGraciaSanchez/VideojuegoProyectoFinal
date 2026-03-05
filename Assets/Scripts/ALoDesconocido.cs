using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ALoDesconocido : MonoBehaviour
{
    private Vector3 coordenadasDestino = new Vector3(0f, 2.1f, 0f);
    public GameObject PanelFundido;
    public GameObject PanelFundidoReves;
    public float duracionAnimacion = 6f;
    public LuzJugador LuzJugador;
    public float tiempoTeletransporte = 4f;
    public GameObject Inicio;
    public AudioSource audioSourceDesconocido;
    public AudioSource final;

    void Start()
    {
        audioSourceDesconocido = GetComponent<AudioSource>();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Jugador"))
        {
            StartCoroutine(SecuenciaCompleta(other.gameObject));
        }
    }

    IEnumerator SecuenciaCompleta(GameObject jugador)
    {
        Time.timeScale = 0f;

        PanelFundido.SetActive(true);

        if (audioSourceDesconocido != null)
        {
            float tiempoTranscurrido = 0f;
            float volumenInicial = audioSourceDesconocido.volume;

            while (tiempoTranscurrido < duracionAnimacion)
            {
                tiempoTranscurrido += Time.unscaledDeltaTime;
                float progreso = tiempoTranscurrido / duracionAnimacion;

                audioSourceDesconocido.volume = Mathf.Lerp(volumenInicial, 0f, progreso);

                yield return null;
            }

            audioSourceDesconocido.volume = 0f;
        }
        yield return new WaitForSecondsRealtime(tiempoTeletransporte);

        Time.timeScale = 1f;

        CharacterController controller = jugador.GetComponent<CharacterController>();
        controller.enabled = false;
        jugador.transform.position = coordenadasDestino;
        controller.enabled = true;

        Inicio.SetActive(false);

        float tiempoRestante = duracionAnimacion - tiempoTeletransporte;
        yield return new WaitForSecondsRealtime(tiempoRestante);

        PanelFundido.SetActive(false);

        PanelFundidoReves.SetActive(true);

        yield return new WaitForSeconds(duracionAnimacion);

        PanelFundidoReves.SetActive(false);

        final.Play();

        LuzJugador.ActivarReducirLuz = true;
    }
}