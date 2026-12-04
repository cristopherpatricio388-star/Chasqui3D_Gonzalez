
using UnityEngine;
using UnityEngine.InputSystem;

public class Movimiento : MonoBehaviour
{
    public float velocidad = 5f;
    public float fuerzaSalto = 6f;
    public float limiteCaida=-10f;
    Vector3 posicionInicial;

    Rigidbody rb;
    Vector3 direccion = Vector3.zero;
    bool pedirSalto = false;
    bool enSuelo = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        posicionInicial = transform.position;
    }

    void Update()
    {
        Keyboard teclado = Keyboard.current;

        if (teclado == null) return;

        float x = 0f;
        float z = 0f;

        if (teclado.aKey.isPressed || teclado.upArrowKey.isPressed)x = -1f;

        if (teclado.dKey.isPressed || teclado.downArrowKey.isPressed)
            x = 1f;

        if (teclado.sKey.isPressed || teclado.leftArrowKey.isPressed)
            z = -1f;

        if (teclado.wKey.isPressed || teclado.rightArrowKey.isPressed)
            z = 1f;

        // Salto
        if (teclado.spaceKey.wasPressedThisFrame ||
            teclado.zKey.wasPressedThisFrame)
        {
            pedirSalto = true;
        }

        direccion = new Vector3(x, 0f, z);

        // Normalizar movimiento
        if (direccion.magnitude > 1f)
            direccion = direccion.normalized;
        if(transform.position.y < limiteCaida) Reaparecer();
    }

    void Reaparecer (){
        rb.linearVelocity=Vector3.zero;
        rb.position=posicionInicial;
    }
    void FixedUpdate()
    {
        Vector3 v = direccion * velocidad;

        v.y = rb.linearVelocity.y;

        // Salto
        if (pedirSalto)
        {
            v.y = fuerzaSalto;
            enSuelo = false;
        }

        rb.linearVelocity = v;

        pedirSalto = false;
    }

    void OnCollisionStay(Collision choque)
    {
        if (choque.GetContact(0).normal.y > 0.5f)
        {
            enSuelo = true;
        }
        if (choque.gameObject.CompareTag("pared")){
            Reaparecer();
        }
    }

    void OnCollisionExit(Collision choque)
    {
        enSuelo = false;
    }
}
