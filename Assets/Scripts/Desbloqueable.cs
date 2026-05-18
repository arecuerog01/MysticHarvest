using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class Desbloqueable : MonoBehaviour
{
    [Header("Identificador de Guardado")]
    public string idUnico;

    [Header("Costes de Construccion")]
    public int costeOro = 0;
    public DatosCultivo materialRequerido;
    public int costeMaterial = 0;

    [Header("Magia Visual")]
    public GameObject objetoParaOcultar;
    public GameObject objetoParaMostrar;

    [Header("Interfaz UI")]
    public TextMeshProUGUI textoUI;

    private bool yaDesbloqueado = false;
    private bool jugadorCerca = false;

    void Start()
    {
        if (!yaDesbloqueado)
        {
            if (objetoParaOcultar != null) objetoParaOcultar.SetActive(true);
            if (objetoParaMostrar != null) objetoParaMostrar.SetActive(false);
        }
        ActualizarVisibilidadTexto();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = true;
            ActualizarVisibilidadTexto();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = false;
            ActualizarVisibilidadTexto();
        }
    }

    private void OnMouseDown()
    {
        if (!yaDesbloqueado && jugadorCerca)
        {
            Interactuar();
        }
        else if (!yaDesbloqueado && !jugadorCerca)
        {
            Debug.Log("Estas demasiado lejos para construir esto.");
        }
    }

    public void Interactuar()
    {
        if (!yaDesbloqueado)
        {
            IntentarDesbloquear();
        }
    }

    void IntentarDesbloquear()
    {
        bool tieneOro = true;
        bool tieneMaterial = true;

        if (costeOro > 0)
        {
            tieneOro = GameManager.instancia.dineroActual >= costeOro;
        }

        if (costeMaterial > 0 && materialRequerido != null)
        {
            int cantidadMaterialMochila = 0;
            GameManager.instancia.inventarioCosechas.TryGetValue(materialRequerido, out cantidadMaterialMochila);
            tieneMaterial = cantidadMaterialMochila >= costeMaterial;
        }

        if (tieneOro && tieneMaterial)
        {
            if (costeOro > 0) GameManager.instancia.GastarDinero(costeOro);
            if (costeMaterial > 0) GameManager.instancia.GastarMaterial(materialRequerido, costeMaterial);

            DesbloquearVisualmente();
        }
    }

    void DesbloquearVisualmente()
    {
        yaDesbloqueado = true;
        if (objetoParaOcultar != null) objetoParaOcultar.SetActive(false);
        if (objetoParaMostrar != null) objetoParaMostrar.SetActive(true);
        ActualizarVisibilidadTexto();

        Collider2D miCollider = GetComponent<Collider2D>();
        if (miCollider != null) miCollider.enabled = false;
    }

    void ActualizarVisibilidadTexto()
    {
        if (textoUI == null) return;

        if (yaDesbloqueado || !jugadorCerca)
        {
            textoUI.gameObject.SetActive(false);
        }
        else
        {
            textoUI.gameObject.SetActive(true);
            string info = "Toque para abrir\n";
            if (costeOro > 0) info += $"Oro: {costeOro}\n";
            if (costeMaterial > 0 && materialRequerido != null) info += $"{materialRequerido.nombreCultivo}: {costeMaterial}";
            textoUI.text = info;
        }
    }

    public Dictionary<string, object> GuardarEstado()
    {
        return new Dictionary<string, object>
        {
            { "desbloqueado", yaDesbloqueado }
        };
    }

    public void CargarEstado(Dictionary<string, object> estado)
    {
        yaDesbloqueado = (bool)estado["desbloqueado"];
        if (yaDesbloqueado)
        {
            DesbloquearVisualmente();
        }
    }
}
