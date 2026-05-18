using UnityEngine;

public class SensorUIGenerador : MonoBehaviour
{
    private GeneradorManager manager;

    void Start()
    {
        // Busca el cerebro del generador en este mismo objeto
        manager = GetComponent<GeneradorManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Si entra el jugador, encendemos la interfaz
        if (collision.CompareTag("Player") && manager != null)
        {
            manager.CambiarVisibilidadUI(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // Si sale el jugador, apagamos la interfaz
        if (collision.CompareTag("Player") && manager != null)
        {
            manager.CambiarVisibilidadUI(false);
        }
    }
}