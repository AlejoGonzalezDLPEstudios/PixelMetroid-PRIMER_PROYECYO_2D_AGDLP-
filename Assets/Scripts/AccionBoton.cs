using System;
using UnityEngine;

public class AccionBoton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Boolean estaPresionado = false;

    private Vector2 posicionInicial;

   

    private Rigidbody2D fisica;


    [Header("Movimiento")]

    [SerializeField, Min(0f)] private float velocity;

    [SerializeField] private Vector2 posicionFinal;

    void Start()
    {
        
    }


    public Boolean estaBotonPresionado()
    {
        if (!estaPresionado) {
            return false;        
        }
        else
        {
            return true;
        }
    }

    private void onCollisionEnter2D(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if (!collision.gameObject.CompareTag("CajaFisicas")) return;

        if (collision.gameObject.TryGetComponent(out MovimientoPlayer2dSaltoMetodo2 jugador))
        {
            estaPresionado = true;
            Vector2.MoveTowards(fisica.position, posicionFinal, velocity * Time.fixedDeltaTime);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        estaBotonPresionado();
    }
}
