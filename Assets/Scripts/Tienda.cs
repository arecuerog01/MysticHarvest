using UnityEngine;

public class Tienda : MonoBehaviour
{
    [Header("Conexión UI")]
    public GameObject panelTienda; // Aquí arrastraremos nuestro PanelTienda

    void Start()
    {
        // Por seguridad, nos aseguramos de que el menú esté cerrado al empezar el juego
        if (panelTienda != null)
        {
            panelTienda.SetActive(false);
        }
    }

    // 1. Cuando el jugador pisa la tienda, ABRIMOS el menú
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<MovimientoJugador>() != null)
        {
            panelTienda.SetActive(true);
        }
    }

    // 2. (Opcional) Si el jugador se aleja de la tienda, CERRAMOS el menú automáticamente
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<MovimientoJugador>() != null)
        {
            panelTienda.SetActive(false);
        }
    }

    // Función simple para el botón "X" de cerrar el menú
    public void Boton_CerrarMenu()
    {
        panelTienda.SetActive(false);
    }
}