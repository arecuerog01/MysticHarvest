using UnityEngine;

public class CamaraSeguimiento : MonoBehaviour
{
    [Header("Objetivo a seguir")]
    public Transform jugador; // Aquí arrastraremos al personaje

    [Header("Configuración de Cámara")]
    [Range(1f, 10f)]
    public float suavidad = 5f; // Contra más alto, más rápido le sigue
    public Vector3 offset = new Vector3(0f, 0f, -10f); // El -10 en la Z es OBLIGATORIO en 2D para no atravesar el suelo

    // Usamos LateUpdate en lugar de Update para las cámaras. 
    // Esto asegura que la cámara se mueva DESPUÉS de que el jugador haya terminado su paso, evitando temblores.
    void LateUpdate()
    {
        if (jugador != null)
        {
            // 1. Calculamos dónde DEBERÍA estar la cámara (posición del jugador + la separación Z)
            Vector3 posicionDeseada = jugador.position + offset;

            // 2. Calculamos el movimiento fluido desde donde está ahora la cámara, hasta donde debería estar
            Vector3 posicionSuavizada = Vector3.Lerp(transform.position, posicionDeseada, suavidad * Time.deltaTime);

            // 3. Movemos la cámara
            transform.position = posicionSuavizada;
        }
    }
}