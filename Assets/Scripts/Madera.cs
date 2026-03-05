using System.Collections;
using UnityEngine;

public class Madera : MonoBehaviour
{
    public LuzJugador luzJugador;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Jugador"))
        {
            if (luzJugador != null)
            {
                luzJugador.RecargarLuz();
                gameObject.SetActive(false);
            }
        }
    }
}