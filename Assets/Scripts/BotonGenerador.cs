using UnityEngine;

public class BotonGenerador : MonoBehaviour
{
    public enum TipoBoton { Desbloquear, MejorarVelocidad, MejorarCantidad, Recoger }
    public TipoBoton tipo;

    // Arrastra aquí el GeneradorBase (el objeto padre) en el Inspector
    public GeneradorManager miManager;
    public Transform jugador;
    public float distanciaMaxima = 5f;

    private void OnMouseDown()
    {
        if (Vector2.Distance(transform.position, jugador.position) <= distanciaMaxima)
        {
            miManager.BotonPulsado(tipo);
        }
    }
}