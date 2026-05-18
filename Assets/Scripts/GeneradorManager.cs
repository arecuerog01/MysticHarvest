using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class GeneradorManager : MonoBehaviour
{
    [Header("Identificador de Guardado")]
    public string idUnico;

    [Header("Configuracion Principal")]
    public DatosCultivo cultivoAgenerar;
    public int costeDesbloqueo = 100;

    [Header("Estado Actual")]
    public bool estaDesbloqueado = false;
    public int cosechasListas = 0;

    [Header("Limites de Nivel")]
    public int nivelMaximo = 100;
    public int nivelVelocidad = 0;
    public int nivelCantidad = 0;

    [Header("Estadisticas Base")]
    public float tiempoProduccionBase = 5f;
    public float cantidadProduccionBase = 1f;

    [Header("Economia Base")]
    public float costeActualVelocidad = 50f;
    public float costeActualCantidad = 50f;

    [Header("Cables Visuales")]
    public GameObject botonVelocidad;
    public GameObject botonCantidad;
    public GameObject botonRecoger;
    public TextMeshProUGUI textoUI;

    private bool jugadorCerca = false;

    void Start()
    {
        ActualizarVisuales();
        if (estaDesbloqueado)
        {
            StartCoroutine(CicloDeProduccion());
        }
    }

    public void BotonPulsado(BotonGenerador.TipoBoton tipo)
    {
        if (tipo == BotonGenerador.TipoBoton.Desbloquear && !estaDesbloqueado)
        {
            if (GameManager.instancia.GastarDinero(costeDesbloqueo))
            {
                estaDesbloqueado = true;
                StartCoroutine(CicloDeProduccion());
                ActualizarVisuales();
            }
        }
        else if (estaDesbloqueado)
        {
            if (tipo == BotonGenerador.TipoBoton.MejorarVelocidad) MejorarVelocidad();
            if (tipo == BotonGenerador.TipoBoton.MejorarCantidad) MejorarCantidad();
            if (tipo == BotonGenerador.TipoBoton.Recoger) RecogerCosecha();
        }
    }

    public void CambiarVisibilidadUI(bool cerca)
    {
        jugadorCerca = cerca;
        ActualizarVisuales();
    }

    // --- AQUÍ ESTÁ EL ÚNICO CAMBIO ---
    float ObtenerMultiplicador(int nivelActual)
    {
        // Se reduce el salto base al 5% (1.05f) y el incremento cada 10 niveles al 0.5% (0.005f)
        float incremento = Mathf.FloorToInt(nivelActual / 10f) * 0.005f;
        return 1.05f + incremento;
    }

    void MejorarVelocidad()
    {
        if (nivelVelocidad >= nivelMaximo) return;
        int costeEntero = Mathf.RoundToInt(costeActualVelocidad);
        if (GameManager.instancia.dineroActual >= costeEntero)
        {
            GameManager.instancia.GastarDinero(costeEntero);
            costeActualVelocidad *= ObtenerMultiplicador(nivelVelocidad);
            nivelVelocidad++;
            ActualizarVisuales();
        }
    }

    void MejorarCantidad()
    {
        if (nivelCantidad >= nivelMaximo) return;
        int costeEntero = Mathf.RoundToInt(costeActualCantidad);
        if (GameManager.instancia.dineroActual >= costeEntero)
        {
            GameManager.instancia.GastarDinero(costeEntero);
            costeActualCantidad *= ObtenerMultiplicador(nivelCantidad);
            nivelCantidad++;
            ActualizarVisuales();
        }
    }

    IEnumerator CicloDeProduccion()
    {
        while (estaDesbloqueado)
        {
            float tiempoReducido = tiempoProduccionBase * Mathf.Pow(0.95f, nivelVelocidad);
            if (tiempoReducido < 0.5f) tiempoReducido = 0.5f;

            yield return new WaitForSeconds(tiempoReducido);

            int cantidadExtra = Mathf.FloorToInt(nivelCantidad * 0.5f);
            int gananciaGota = Mathf.RoundToInt(cantidadProduccionBase) + cantidadExtra;

            cosechasListas += gananciaGota;
            ActualizarVisuales();
        }
    }

    void RecogerCosecha()
    {
        if (cosechasListas > 0)
        {
            GameManager.instancia.GuardarEnMochila(cultivoAgenerar, cosechasListas);
            cosechasListas = 0;
            ActualizarVisuales();
        }
    }

    void ActualizarVisuales()
    {
        // 1. Textos: Aparecen SIEMPRE al acercarse y desaparecen al alejarse
        if (textoUI != null)
        {
            textoUI.gameObject.SetActive(jugadorCerca);

            if (jugadorCerca)
            {
                if (!estaDesbloqueado)
                {
                    textoUI.text = "Desbloquear\n" + costeDesbloqueo + " Oro";
                }
                else
                {
                    float tR = tiempoProduccionBase * Mathf.Pow(0.95f, nivelVelocidad);
                    int cE = Mathf.FloorToInt(nivelCantidad * 0.5f);

                    string nombreGen = cultivoAgenerar != null ? cultivoAgenerar.nombreCultivo : "Desconocido";
                    int costoVel = Mathf.RoundToInt(costeActualVelocidad);
                    int costoCan = Mathf.RoundToInt(costeActualCantidad);
                    int produccionTotal = Mathf.RoundToInt(cantidadProduccionBase) + cE;

                    string info = $"Gen: {nombreGen}\n";
                    info += $"Listos: {cosechasListas}\n";
                    info += $"Vel: {tR:F1}s | Nv.{nivelVelocidad}\n";
                    info += $"({costoVel})\n";
                    info += $"Prod: {produccionTotal} (+{cE}) |\n";
                    info += $"Nv.{nivelCantidad} ({costoCan})";

                    textoUI.text = info;
                }
            }
        }

        // 2. Botones: Permanecen INVISIBLES hasta comprarlo. Una vez comprado, VISIBLES SIEMPRE.
        if (!estaDesbloqueado)
        {
            if (botonVelocidad != null) botonVelocidad.SetActive(false);
            if (botonCantidad != null) botonCantidad.SetActive(false);
            if (botonRecoger != null) botonRecoger.SetActive(false);
        }
        else
        {
            if (botonVelocidad != null) botonVelocidad.SetActive(true);
            if (botonCantidad != null) botonCantidad.SetActive(true);
            if (botonRecoger != null) botonRecoger.SetActive(true);
        }
    }

    public Dictionary<string, object> GuardarEstado()
    {
        return new Dictionary<string, object>
        {
            { "desbloqueado", estaDesbloqueado },
            { "cosechas", cosechasListas },
            { "nvlVel", nivelVelocidad },
            { "nvlCan", nivelCantidad },
            { "costeVel", costeActualVelocidad },
            { "costeCan", costeActualCantidad }
        };
    }

    public void CargarEstado(Dictionary<string, object> estado)
    {
        StopAllCoroutines();

        estaDesbloqueado = (bool)estado["desbloqueado"];
        cosechasListas = int.Parse(estado["cosechas"].ToString());
        nivelVelocidad = int.Parse(estado["nvlVel"].ToString());
        nivelCantidad = int.Parse(estado["nvlCan"].ToString());
        costeActualVelocidad = float.Parse(estado["costeVel"].ToString());
        costeActualCantidad = float.Parse(estado["costeCan"].ToString());

        ActualizarVisuales();

        if (estaDesbloqueado)
        {
            StartCoroutine(CicloDeProduccion());
        }
    }
}