using Unity.VisualScripting;
using UnityEngine;

public class ControlTactil : MonoBehaviour
{
    [Header("Configuración del Jugador")]
    public Transform jugador;
    public float radioDeAccion = 2.5f;

    [Header("Semilla Seleccionada")]
    public DatosCultivo semillaSeleccionada;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            DetectarToque();
        }
    }

    private void DetectarToque()
    {
        Vector2 posicionMundo = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D objetoTocado = Physics2D.OverlapPoint(posicionMundo);

        // ¡Todo tiene que ir DENTRO de este 'if' para asegurarnos de que hemos tocado algo válido!
        if (objetoTocado != null)
        {
            float distancia = Vector2.Distance(jugador.position, objetoTocado.transform.position);

            // COMPROBACIÓN 1: ¿Es una parcela de tierra?
            Parcela parcela = objetoTocado.GetComponent<Parcela>();
            if (parcela != null)
            {
                if (distancia <= radioDeAccion)
                {
                    parcela.Interactuar(semillaSeleccionada);
                }
                else Debug.Log("Estás demasiado lejos de esta parcela.");

                return;
            }

            // COMPROBACIÓN 2: ¿Es una roca de minería?
            MenaMineral roca = objetoTocado.GetComponent<MenaMineral>();
            if (roca != null)
            {
                if (distancia <= radioDeAccion)
                {
                    roca.Interactuar();
                }
                else Debug.Log("Estás demasiado lejos de la roca.");

                return;
            }

            // COMPROBACIÓN 3: ¿Es un puente o construcción?
            Desbloqueable construccion = objetoTocado.GetComponent<Desbloqueable>();
            if (construccion != null)
            {
                if (distancia <= radioDeAccion)
                {
                    construccion.Interactuar();
                }
                else Debug.Log("Estás demasiado lejos para construir.");

                return;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (jugador != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(jugador.position, radioDeAccion);
        }
    }
}