using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamaraJugador : MonoBehaviour
{
    public Transform Jugador;
    public Vector3 Offset = new Vector3(0f, 5f, -7f);
    public float Suavizado = 5f;

    void Start()
    {
        transform.position = Jugador.position + Offset;
        transform.LookAt(Jugador);
    }

    void LateUpdate()
    {
        if (Jugador == null) return;

        Vector3 posicionDeseada = Jugador.position + Offset;
        transform.position = Vector3.Lerp(transform.position, posicionDeseada, Suavizado * Time.deltaTime);
        transform.LookAt(Jugador);
    }

    public void ResetearCamara()
    {
        transform.position = Jugador.position + Offset;
        transform.LookAt(Jugador);
    }
}
