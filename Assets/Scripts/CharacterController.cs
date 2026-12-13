using System.Security.Cryptography;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;


public class CharacterController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad;
    [SerializeField] private float alturaSalto;
    [SerializeField] private bool isGrounded;
    public float velocidadVertical;
    private Rigidbody rb;
    private PlayerInput input;
    private InputAction mover;
    private InputAction saltar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input = GetComponent<PlayerInput>();
        rb=GetComponent<Rigidbody>();
        mover=input.actions["Movement"];
        saltar=input.actions["Jump"];
    }

    // Update is called once per frame
    void Update()
    {
        Movimiento();
    }
    

    void Movimiento()
    {
        //1.-Leer el input
        Vector2 entrada = mover.ReadValue<Vector2>();

        //2.-Calcular direccion
        Vector3 direccion = new Vector3 (1,1,1);
        direccion.x = velocidad*entrada.x;
        direccion.z = velocidad*entrada.y;
        Vector3.ClampMagnitude(direccion,1f);
        
        //Gestionar la velocidad en Y
        if (isGrounded&&saltar.WasPressedThisFrame())
        {
            rb.AddForce(Vector3.up*alturaSalto, ForceMode.Impulse);
        }
        
        //3.-Calcular vector movimiento final
        //4.-Mover el personaje
        rb.AddForce(direccion, ForceMode.Force);
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.tag == "Slow")
        {
            rb.mass*=3f;
        }
        if (collider.gameObject.tag == "Speed")
        {
            rb.mass/=2f;
        }
    }

    void OnTriggerExit(Collider collider)
    {
        if (collider.gameObject.tag == "Slow")
        {
            rb.mass/=3f;
        }
        if (collider.gameObject.tag == "Speed")
        {
            rb.mass*=2f;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        isGrounded=true;
    }
    void OnCollisionExit(Collision collision)
    {
        isGrounded=false;
    }
}

