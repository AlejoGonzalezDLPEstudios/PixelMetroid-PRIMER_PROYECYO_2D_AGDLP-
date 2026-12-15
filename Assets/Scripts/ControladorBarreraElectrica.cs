using UnityEngine;

public class ControladorBarreraElectrica : MonoBehaviour
{
    [Header("PuntoDeSalida")]
    [SerializeField] private Transform puntoSalida;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public Vector2 getPuntoSalidaPortal()
    {
        return (Vector2)puntoSalida.position;
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        //if (!collision.gameObject.CompareTag("Player")) return;

        //if (collision.gameObject.TryGetComponent(out MovimientoPlayer2dSaltoMetodo2 jugador))
        //{
        //    //jugador.quitarVida();
        //    //jugador.ReaparecerJugador();

        //    jugador.ReaparecerJugadorPortal();
        //}
        //else
        //{
        //    Debug.LogError("El objeto Player requiere un Script de controlador en la raíz.");
        //}

        if (!collision.gameObject.CompareTag("Player")) return;

        if (collision.gameObject.TryGetComponent(out MovimientoPlayer2dSaltoMetodo2 jugador))
        {
            if (puntoSalida == null)
            {
                Debug.LogError("El portal no tiene punto de salida asignado", this);
                return;
            }

            jugador.quitarVida();
            jugador.quitarVida();
            jugador.ReaparecerJugadorPortal(puntoSalida.position);
        }
        else
        {
            Debug.LogError("El objeto Player requiere el script de movimiento en la raíz.");
        }

    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
