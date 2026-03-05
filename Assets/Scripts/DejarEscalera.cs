using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DejarEscalera : MonoBehaviour
{
    private bool jugadorCerca = false;
    private CogerEscalera scriptCogerEscalera;
    public bool escaleraColocada = false;
    public GameObject escalera;
    public GameObject panelDejarEscalera;

    void Start()
    {
        scriptCogerEscalera = FindObjectOfType<CogerEscalera>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (jugadorCerca && scriptCogerEscalera.tieneEscalera)
            {
                escalera.SetActive(true);
                scriptCogerEscalera.tieneEscalera = false;
                escaleraColocada = true;
            }
            if (!scriptCogerEscalera.tieneEscalera)
            {
                panelDejarEscalera.SetActive(false);
            }

        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Jugador"))
        {
            jugadorCerca = true;
            if (scriptCogerEscalera.tieneEscalera)
            {
                panelDejarEscalera.SetActive(true);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Jugador"))
        {
            jugadorCerca = false;
            panelDejarEscalera.SetActive(false);
        }
    }

}