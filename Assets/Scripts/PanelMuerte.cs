using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PanelMuerte : MonoBehaviour
{
    public Button BotonReiniciar;
    public Button BotonSalir;
    public bool ReintentarPulsado = false;
    public LuzJugador LuzJugador;

    void Start()
    {
        BotonReiniciar.onClick.AddListener(Reintentar);
        BotonSalir.onClick.AddListener(Salir);
    }

    public void Reintentar()
    {
        Time.timeScale = 1f;

        if (LuzJugador != null)
        {
            Time.timeScale = 1f;
            ReintentarPulsado = true;
            LuzJugador.RecargarLuz();
        }

        gameObject.SetActive(false);
    }

    public void Salir()
    {
        Application.Quit();
    }
}