using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lobo : MonoBehaviour
{
    public float velocidadMovimiento = 5f;
    public bool debeAvanzar = false;

    public float fuerzaEmpuje = 10f;
    public GameObject Ojos;
    public PanelMuerte panelMuerteScript;
    private Vector3 posicionInicial;

    public EmpiezaLobo empiezaLobo;
    public PersigueLobo persigueLobo;
    public GameObject ArbolesAtras;
    private Animator animator;
    public GameObject MaderasVuelta;
    public LuzJugador LuzJugador;
    public GameObject HasSobrevivido;
    public AudioSource AudioLobo;

    private bool audioReproducido = false;
    void Start()
    {
        posicionInicial = gameObject.transform.position;
        Ojos.SetActive(false);
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (debeAvanzar)
        {
            if (!audioReproducido && AudioLobo != null)
            {
                AudioLobo.Play();
                audioReproducido = true;
            }

            HasSobrevivido.SetActive(true);
            ArbolesAtras.SetActive(false);
            MaderasVuelta.SetActive(true);
            Ojos.SetActive(true);
            transform.Translate(Vector3.back * velocidadMovimiento * Time.deltaTime);
            animator.SetBool("Avanzar", true);
        }
        else
        {
            animator.SetBool("Avanzar", false);
            audioReproducido = false;
        }

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Jugador"))
        {
            LuzJugador.luz.intensity -= 1;

            CharacterController controller = other.GetComponent<CharacterController>();

            if (controller != null)
            {
                controller.Move(new Vector3(0, 2f, -fuerzaEmpuje));
            }
        }
    }

    public void resetearLobo()
    {
        if (panelMuerteScript.ReintentarPulsado)
        {
            if (AudioLobo != null && AudioLobo.isPlaying)
            {
                AudioLobo.Stop();
            }
            audioReproducido = false;
            debeAvanzar = false;
            ArbolesAtras.SetActive(true);
            HasSobrevivido.SetActive(false);
            empiezaLobo.ReactivarTodasLasMaderas();
            persigueLobo.ReactivarTodasLasMaderas();
            MaderasVuelta.SetActive(false);
            transform.position = posicionInicial;
            Ojos.SetActive(false);
            return;
        }
    }
}