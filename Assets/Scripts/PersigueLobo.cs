using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PersigueLobo : MonoBehaviour
{
    public int numeroHijosActivos;
    void Update()
    {
        numeroHijosActivos = 0;

        foreach (Transform hijo in transform)
        {
            if (hijo.gameObject.activeSelf)
            {
                numeroHijosActivos++;
            }
        }

        if (numeroHijosActivos <= 0)
        {

        }
    }

    public void ReactivarTodasLasMaderas()
    {
        foreach (Transform hijo in transform)
        {
            hijo.gameObject.SetActive(true);
        }
    }
}
