using System;
using UnityEngine;

public class AccionBoton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    [Header("Movimiento")]

    [SerializeField, Min(0f)] private float velocity = 2f;

    [SerializeField] private Vector2 posicionFinal;
    [SerializeField] private float densidadBajada;



    private Boolean estaPresionado = false;

    private Vector2 posicionInicial;   

    private Rigidbody2D fisica;

    Vector2 destino;



    void Start()
    {
        
    }


    void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        posicionInicial = fisica.position;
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

    

    private void OnTriggerEnter2D(Collider2D collision)
    {


        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("CajaFisicas"))
        {
            estaPresionado = true;
            //Vector2.MoveTowards(fisica.position, posicionFinal, velocity * Time.fixedDeltaTime);
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("CajaFisicas"))
        {
            estaPresionado = false;

                }

    }

    private void OnTriggerStay2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("CajaFisicas"))
        {
            estaPresionado = true;
        }

    }

    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //   // if (!collision.gameObject.CompareTag("Player") || !collision.gameObject.CompareTag("CajaFisicas")) return;


    //    if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("CajaFisicas"))
    //    {
    //        estaPresionado = true;
    //        //Vector2.MoveTowards(fisica.position, posicionFinal, velocity * Time.fixedDeltaTime);
    //    }


    //private void OnCollisionExit2D(Collision2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("CajaFisicas"))
    //    {
    //        estaPresionado = false;
           
    //    }
    //}

    //private void OnCollisionStay2D(Collision2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("CajaFisicas"))
    //    {
    //        estaPresionado = true;
    //    }
    //}

    // Update is called once per frame
    
void Update()
    {
        
    }

    void FixedUpdate()
    {
        //Vector2 destino = estaBotonPresionado() ? posicionFinal : posicionInicial;


        

        if (estaBotonPresionado())
        {
            //destino.y = posicionInicial.y - densidadBajada;
            //destino.x = posicionInicial.x;

            destino = posicionFinal;

        } else
        {
            // destino.y = posicionInicial.y + densidadBajada;
            // destino.x = posicionInicial.x;

            destino = posicionInicial;
        }

        destino.x = fisica.position.x;

        //fisica.MovePosition(Vector2.MoveTowards(fisica.position, destino, velocity * Time.fixedDeltaTime));

        moverse();

        

    }

    private void moverse() { fisica.MovePosition(Vector2.MoveTowards(fisica.position, destino, velocity * Time.fixedDeltaTime));  }

    //fisica.MovePosition(Vector2.MoveTowards(fisica.position, destino, velocity * Time.fixedDeltaTime));


    

}


