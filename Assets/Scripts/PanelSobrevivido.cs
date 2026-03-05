using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelSobrevivido : MonoBehaviour
{
    public Button BotonSalir;

    void Start()
    {
        BotonSalir.onClick.AddListener(Salir);
    }
    public void Salir()
    {
        Application.Quit();
    }
}
