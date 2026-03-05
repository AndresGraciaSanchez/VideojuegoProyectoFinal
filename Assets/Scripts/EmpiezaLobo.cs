using UnityEngine;

public class EmpiezaLobo : MonoBehaviour
{
    public int numeroHijosActivos;
    public Lobo lobo;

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
            lobo.debeAvanzar = true;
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