using UnityEngine;
using UnityEngine.EventSystems;

public class BotonGallinero : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum AccionBoton { Comprar, Comida, Recoger }
    [Header("¿Qué hace este botón?")]
    public AccionBoton accion;

    [Header("Seguridad")]
    public Transform jugador;
    public float distanciaMaxima = 3f;

    // --- NUEVO: El botón guardará su propio corral ---
    private GallineroManager miCorral;

    void Start()
    {
        // El botón busca al Manager que está por encima de él en la Jerarquía (su padre/abuelo)
        miCorral = GetComponentInParent<GallineroManager>();

        if (miCorral == null)
        {
            Debug.LogError("El botón no encuentra su GallineroManager. ¡Asegúrate de que está dentro de la carpeta del corral!");
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (Vector2.Distance(transform.position, jugador.position) <= distanciaMaxima)
        {
            miCorral.IniciarAccion(accion); // Le habla solo a SU corral
        }
        else
        {
            Debug.Log("Estás muy lejos del corral.");
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        miCorral.DetenerAccion(accion); // Le habla solo a SU corral
    }
}