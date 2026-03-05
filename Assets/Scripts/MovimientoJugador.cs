using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    public float Velocidad = 6f;
    public float Gravedad = -9.81f;

    private CharacterController controller;
    private Animator animator;
    private float velocidadY;
    private Vector2 lastDirection = Vector2.down;

    public GameObject PanelJugar;
    public GameObject PanelNegro;
    public AudioSource audioSource;

    void Awake()
    {
        PanelNegro.SetActive(true);
        PanelNegro.transform.SetAsFirstSibling();
        PanelJugar.SetActive(true);
        PanelJugar.transform.SetAsLastSibling();
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        Mover();
    }

    void Mover()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 movimiento = new Vector3(x, 0f, z);
        Vector3 movimientoNormalizado = movimiento.normalized;

        controller.Move(movimientoNormalizado * Velocidad * Time.deltaTime);

        Vector2 animDireccion = new Vector2(movimiento.x, movimiento.z);

        bool isMoving = movimiento.magnitude > 0.01f;

        if (isMoving)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
        else
        {
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }

        if (isMoving)
        {
            if (Mathf.Abs(animDireccion.x) > 0.01f)
            {
                animDireccion = new Vector2(animDireccion.x, 0);
            }
            else if (Mathf.Abs(animDireccion.y) > 0.01f)
            {
                animDireccion = new Vector2(0, animDireccion.y);
            }

            animDireccion.Normalize();

            if (!(animDireccion.x == 0 && animDireccion.y > 0))
            {
                lastDirection = animDireccion;
            }
        }

        animator.SetBool("IsMoving", isMoving);

        if (isMoving)
        {
            animator.SetFloat("MoveX", animDireccion.x);
            animator.SetFloat("MoveY", animDireccion.y);
        }
        else
        {
            animator.SetFloat("MoveX", lastDirection.x);
            animator.SetFloat("MoveY", lastDirection.y);
        }

        if (controller.isGrounded && velocidadY < 0)
        {
            velocidadY = -2f;
        }

        velocidadY += Gravedad * Time.deltaTime;
        controller.Move(Vector3.up * velocidadY * Time.deltaTime);
    }

}