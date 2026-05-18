using UnityEngine;

public class ControlUIGallinero : MonoBehaviour
{
    [Header("Interfaz del Gallinero")]
    public GameObject textoInfo; // Aquí enchufaremos el texto

    void Start()
    {
        // Por seguridad, apagamos el texto nada más empezar el juego
        if (textoInfo != null)
        {
            textoInfo.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Si el jugador entra en la zona invisible, ENCENDEMOS el texto
        if (collision.CompareTag("Player"))
        {
            textoInfo.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // Si el jugador sale de la zona, APAGAMOS el texto
        if (collision.CompareTag("Player"))
        {
            textoInfo.SetActive(false);
        }
    }
}