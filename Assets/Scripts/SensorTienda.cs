using UnityEngine;

public class SensorTienda : MonoBehaviour
{
    [Header("Conexión UI")]
    public GameObject panelTienda;

    [Header("Configuración de Interacción")]
    public Transform jugador; // Necesitamos saber dónde está el jugador
    public float distanciaMaxima = 3f; // Distancia máxima para poder hablar con el tendero

    // Esta función detecta automáticamente clics de ratón o toques en la pantalla del móvil
    private void OnMouseDown()
    {
        // 1. Calculamos la distancia entre la tienda y el jugador
        float distancia = Vector2.Distance(transform.position, jugador.position);

        // 2. Si el jugador está lo suficientemente cerca, abrimos la tienda
        if (distancia <= distanciaMaxima)
        {
            panelTienda.SetActive(true);
        }
        else
        {
            // Opcional: Mostrar un mensajito en consola si toca desde muy lejos
            Debug.Log("Estás muy lejos. ¡Acércate a la tienda para interactuar!");
        }
    }
}