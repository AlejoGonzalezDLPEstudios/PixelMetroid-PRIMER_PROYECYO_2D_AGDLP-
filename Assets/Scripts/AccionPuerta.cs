using UnityEngine;

public class AccionPuerta : MonoBehaviour
{

    [Header("Movimiento")]

    [SerializeField, Min(0f)] private float velocity = 2f;


    [SerializeField] private Vector2 posicionFinal;
    private Vector2 posicionInicial;

    [SerializeField] private AccionBoton boton;

    private Rigidbody2D fisica;



    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        posicionInicial = fisica.position;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }



    // Update is called once per frame
    void Update()
    {
        
    }


    void FixedUpdate()
    {
        if (boton.estaBotonPresionado())
        {
            Vector2 destino = posicionFinal;
            fisica.MovePosition(Vector2.MoveTowards(fisica.position, destino, velocity * Time.fixedDeltaTime));
        } else
        {
            Vector2 destino = posicionInicial;

            fisica.MovePosition(Vector2.MoveTowards(fisica.position, destino, velocity * Time.fixedDeltaTime));
        }

        Debug.Log($"Presionado: Inicial Y: {posicionInicial.y} | Final Y: {posicionFinal.y} | Actual Y: {fisica.position.y}");
    }
}
