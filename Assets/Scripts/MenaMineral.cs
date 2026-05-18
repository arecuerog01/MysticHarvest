using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MenaMineral : MonoBehaviour
{
    [Header("Identificador de Guardado")]
    public string idUnico; // <-- Rellenar en Inspector

    [Header("Datos del Mineral")]
    public DatosCultivo datosMineral;

    private SpriteRenderer miSprite;
    private bool estaLista = true;

    void Start()
    {
        miSprite = GetComponent<SpriteRenderer>();

        // Si despus de cargar partida sigue lista
        if (datosMineral != null && estaLista)
        {
            miSprite.sprite = datosMineral.spriteFase2_Listo;
        }
    }

    public void Interactuar()
    {
        if (estaLista)
        {
            StartCoroutine(RutinaPicar());
        }
    }

    IEnumerator RutinaPicar()
    {
        estaLista = false;
        miSprite.sprite = datosMineral.spriteFase1_Creciendo;

        int cantidad = Random.Range(datosMineral.cantidadMinima, datosMineral.cantidadMaxima + 1);

        if (GameManager.instancia != null)
        {
            GameManager.instancia.GuardarEnMochila(datosMineral, cantidad);
        }

        yield return new WaitForSeconds(datosMineral.tiempoBaseCrecimiento);

        estaLista = true;
        miSprite.sprite = datosMineral.spriteFase2_Listo;
    }

    // ==========================================
    // MTODOS DE GUARDADO EN NUBE
    // ==========================================
    public Dictionary<string, object> GuardarEstado()
    {
        return new Dictionary<string, object>
        {
            { "lista", estaLista }
        };
    }

    public void CargarEstado(Dictionary<string, object> estado)
    {
        estaLista = (bool)estado["lista"];

        if (miSprite == null) miSprite = GetComponent<SpriteRenderer>();

        if (estaLista)
        {
            miSprite.sprite = datosMineral.spriteFase2_Listo;
        }
        else
        {
            miSprite.sprite = datosMineral.spriteFase1_Creciendo;
            // Reactivamos el temporizador de forma simple sin clculo offline
            StartCoroutine(RutinaRegenerar());
        }
    }

    IEnumerator RutinaRegenerar()
    {
        yield return new WaitForSeconds(datosMineral.tiempoBaseCrecimiento);
        estaLista = true;
        miSprite.sprite = datosMineral.spriteFase2_Listo;
    }
}
