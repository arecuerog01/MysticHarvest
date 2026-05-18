using UnityEngine;
using System.Collections;

public class MovimientoAnimal : MonoBehaviour
{
    [Header("Configuración")]
    public float velocidad = 1.5f;
    public float tiempoEsperaMin = 1f;
    public float tiempoEsperaMax = 4f;

    // --- NUEVO: El Manager rellenará esto al comprar el animal ---
    [HideInInspector] public Transform miCasa;

    private Vector2 destino;
    private BoxCollider2D limites;
    private bool estaMoviendose = false;

    void Start()
    {
        // En vez de buscar en todo el mapa, buscamos el "LimitesCorral" 
        // que está dentro de la carpeta de "miCasa" (el corral donde nació)
        if (miCasa != null)
        {
            Transform objetoLimites = miCasa.Find("LimitesCorral");
            if (objetoLimites != null)
            {
                limites = objetoLimites.GetComponent<BoxCollider2D>();
            }
        }

        // Si ha encontrado sus límites correctamente, empieza a moverse
        if (limites != null)
        {
            StartCoroutine(RutinaMovimiento());
        }
        else
        {
            Debug.LogWarning("Un animal ha nacido sin corral asignado o no encuentra sus límites.");
        }
    }

    void Update()
    {
        if (estaMoviendose && limites != null)
        {
            // Moverse hacia el punto elegido
            transform.position = Vector2.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);

            // Si ha llegado al destino, deja de moverse
            if (Vector2.Distance(transform.position, destino) < 0.1f)
            {
                estaMoviendose = false;
            }
        }
    }

    IEnumerator RutinaMovimiento()
    {
        while (true) // Bucle infinito de vida
        {
            if (!estaMoviendose)
            {
                // 1. Elegir un nuevo punto al azar
                ElegirNuevoDestino();
                estaMoviendose = true;
            }

            // 2. Esperar un tiempo aleatorio
            float tiempoEspera = Random.Range(tiempoEsperaMin, tiempoEsperaMax);
            yield return new WaitForSeconds(tiempoEspera);
        }
    }

    void ElegirNuevoDestino()
    {
        // Calculamos un punto X e Y al azar dentro de los límites de SU corral
        float xAleatorio = Random.Range(limites.bounds.min.x, limites.bounds.max.x);
        float yAleatorio = Random.Range(limites.bounds.min.y, limites.bounds.max.y);

        destino = new Vector2(xAleatorio, yAleatorio);
    }
}