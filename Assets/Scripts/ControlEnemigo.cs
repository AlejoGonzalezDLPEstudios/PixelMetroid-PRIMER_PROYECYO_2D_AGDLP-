using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]

public class ControlEnemigo : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocity = 3f;
    public Vector2 posicionFinal;
    private Vector2 posicionInicial;
    private Boolean movimientoHaciaArriba = true;
       

    [SerializeField] private float margenTolerancia = 0.5f;

    // [SerializeField] private SpriteRenderer renderizador;
    private SpriteRenderer renderizador;

    private Rigidbody2D fisica;


    [Header("Colision Superior")]

    [SerializeField] private Transform bolaColisionSuperior;
    [SerializeField, Range(1, 10)] private int gananciaPuntuación = 5;
    [SerializeField] private float fuerzaReboteJugador = 15f;

    //private MovimientoPlayer2dSaltoMetodo2 jugador;


    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();

        renderizador = GetComponentInChildren<SpriteRenderer>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posicionInicial = fisica.position;

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        if (collision.gameObject.TryGetComponent(out MovimientoPlayer2dSaltoMetodo2 jugador))
        {
            jugador.quitarVida();
            
        }
        else
        {
            Debug.LogError("El objeto Player requiere un Script de controlador en la raíz.");
        }
    }

    private void FixedUpdate()
    {
        MovimientoEnemigoVertical();
    }

    private void MovimientoEnemigoVertical()
    {
        Vector2 posicionObjetivo;

        if (velocity <= 0)  return;        

        posicionObjetivo = movimientoHaciaArriba ? posicionFinal : posicionInicial;

        //renderizador.flipX = false;

        Vector2 direccion = (posicionObjetivo - fisica.position).normalized;


        fisica.MovePosition(Vector2.MoveTowards(fisica.position, posicionObjetivo, velocity * Time.fixedDeltaTime));



        if (Mathf.Abs(direccion.x) > 0.1f) //Aqui es donde indicamos que, al haber un movimiento significativo hacia la direccion concreta, volteamos el sprite
        {
            renderizador.flipX = direccion.x > 0;
        }

        if (Vector2.Distance(fisica.position, posicionObjetivo) <= margenTolerancia)
        {
            movimientoHaciaArriba = !movimientoHaciaArriba;
        }

        





        //if (Vector2.Distance(fisica.position, posicionObjetivo) <= margenTolerancia)
        //{
        //    movimientoHaciaArriba = !movimientoHaciaArriba;
        //    
        //
        //    renderizador.flipX = true;
        //}


        //if (movimientoHaciaArriba)
        //{
        //    posicionObjetivo = posicionFinal;
        //}
        //else
        //{
        //    posicionObjetivo = posicionInicial;
        //}


        //if (Vector2.Distance(fisica.position, posicionObjetivo) <= margenTolerancia)
        //{
        //    movimientoHaciaArriba = !movimientoHaciaArriba; //esto es como cambiar el valor de falso a verdadero con un IF, ya que ponerlo así "!movimientoHaciaArriba" con la exclamacion, invierte el resultado

        //    posicionObjetivo = movimientoHaciaArriba ? posicionFinal : posicionInicial;

        //    fisica.MovePosition(Vector2.MoveTowards(fisica.position, posicionObjetivo, velocity));
        //}
    }


    private void OrientarSprite()
    {
        if (renderizador == null) // Si es valor de renderizado es nulo, nos salimos del programa
        {
            return;
        }

        if (fisica.linearVelocity.x > 0) // Si la velocidad lineal del jugador es mayor a cero, significa que se esta moviendo a la derecha, por ende, no activamos el flipeo del sprite
        {
            renderizador.flipX = false;
        }

        if (fisica.linearVelocity.x < 0) // por otro lado, si la velocidad lineal del jugador es menor a cero, significa que se esta moviendo a la izquierda, por ende, SI tenemos que activar el flipeo del sprite
        {
            renderizador.flipX = true;
        }
    }

    private void dañoRecibidoDeJugador(MovimientoPlayer2dSaltoMetodo2 jugador) 
    {
        jugador.IncrementoPutuacion(gananciaPuntuación);


        if (renderizador != null)
        {
            renderizador.color = Color.mediumVioletRed;            
        }

        fisica.simulated = false;
        GetComponent<Collider2D>().enabled = false; 
        
        Destroy(gameObject, 0.30f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("BolaColisionInferiorJugador")) {  return; }

        MovimientoPlayer2dSaltoMetodo2 jugador = collision.GetComponentInParent<MovimientoPlayer2dSaltoMetodo2>();
        Rigidbody2D rigidJugador = collision.GetComponent<Rigidbody2D>();

        if (jugador != null)
        {
            dañoRecibidoDeJugador(jugador);

            if (rigidJugador != null)
            {
                rigidJugador.linearVelocity = new Vector2(rigidJugador.linearVelocity.x, fuerzaReboteJugador);
            }
            
        }

        //if (collision.CompareTag("BolaColisionInferiorJugador"))
        //{
        //    dañoRecibidoDeJugador();
        //}
    }
}
