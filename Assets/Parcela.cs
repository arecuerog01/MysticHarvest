using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Parcela : MonoBehaviour
{
    [Header("Identificador de Guardado")]
    public string idUnico; // <-- MUY IMPORTANTE, rellenar en el Inspector

    private SpriteRenderer miSprite;

    // ESTADOS DE LA TIERRA
    private bool estaVacia = true;
    private bool estaCreciendo = false;
    private bool estaLista = false;

    private DatosCultivo cultivoActual;

    void Start()
    {
        miSprite = GetComponent<SpriteRenderer>();

        // Si despus de cargar la partida sigue vaca, ocultamos el sprite
        if (estaVacia && !estaLista && !estaCreciendo)
        {
            miSprite.sprite = null;
        }
        miSprite.color = Color.white;
    }

    public void Interactuar(DatosCultivo semillaDelJugador)
    {
        if (estaVacia)
        {
            if (semillaDelJugador == null) return;

            if (GameManager.instancia.GastarSemilla(semillaDelJugador.idCultivo))
            {
                StartCoroutine(RutinaCrecimiento(semillaDelJugador));
            }
        }
        else if (estaLista)
        {
            Cosechar();
        }
    }

    IEnumerator RutinaCrecimiento(DatosCultivo datos)
    {
        estaVacia = false;
        estaCreciendo = true;
        cultivoActual = datos;
        miSprite.sprite = datos.spriteFase1_Creciendo;

        yield return new WaitForSeconds(datos.tiempoBaseCrecimiento);

        estaCreciendo = false;
        estaLista = true;
        miSprite.sprite = datos.spriteFase2_Listo;
    }

    void Cosechar()
    {
        int cantidad = Random.Range(cultivoActual.cantidadMinima, cultivoActual.cantidadMaxima + 1);
        if (GameManager.instancia != null)
        {
            GameManager.instancia.GuardarEnMochila(cultivoActual, cantidad);
        }

        estaLista = false;
        estaVacia = true;
        cultivoActual = null;
        miSprite.sprite = null;
    }

    // ==========================================
    // MTODOS DE GUARDADO EN NUBE
    // ==========================================
    public Dictionary<string, object> GuardarEstado()
    {
        return new Dictionary<string, object>
        {
            { "vacia", estaVacia },
            { "creciendo", estaCreciendo },
            { "lista", estaLista },
            { "idSemilla", cultivoActual != null ? cultivoActual.idCultivo : "" }
        };
    }

    public void CargarEstado(Dictionary<string, object> estado)
    {
        estaVacia = (bool)estado["vacia"];
        estaCreciendo = (bool)estado["creciendo"];
        estaLista = (bool)estado["lista"];

        string idSemilla = estado["idSemilla"].ToString();

        if (!string.IsNullOrEmpty(idSemilla) && GameManager.instancia != null)
        {
            cultivoActual = GameManager.instancia.ObtenerDatosCultivo(idSemilla);
        }

        // Aplicamos visuales
        if (miSprite == null) miSprite = GetComponent<SpriteRenderer>();

        if (estaLista)
        {
            miSprite.sprite = cultivoActual.spriteFase2_Listo;
        }
        else if (estaCreciendo)
        {
            miSprite.sprite = cultivoActual.spriteFase1_Creciendo;
            // Reiniciamos la corrutina porque dijimos que no contara tiempo offline
            StartCoroutine(RutinaCrecimiento(cultivoActual));
        }
        else
        {
            miSprite.sprite = null;
        }
    }
}
