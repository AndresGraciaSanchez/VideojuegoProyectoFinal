using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CogerEscalera : MonoBehaviour
{
    public bool tieneEscalera = false;
    private bool jugadorCerca = false;
    private DejarEscalera scriptDejarEscalera;
    public GameObject panelCogerEscalera;
    public GameObject escalera;

    void Start()
    {
        scriptDejarEscalera = FindObjectOfType<DejarEscalera>();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (jugadorCerca && !scriptDejarEscalera.escaleraColocada)
            {
                tieneEscalera = true;
                escalera.SetActive(false);
            }
            if (tieneEscalera)
            {
                panelCogerEscalera.SetActive(false);
            }

        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Jugador"))
        {
            jugadorCerca = true;
            panelCogerEscalera.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Jugador"))
        {
            jugadorCerca = false;
            panelCogerEscalera.SetActive(false);
        }
    }

}