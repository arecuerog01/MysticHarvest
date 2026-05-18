using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class SelectorSemillas : MonoBehaviour
{
    [Header("UI del Selector")]
    public GameObject panelSelector;
    public Image imagenSemillaUI;
    public TextMeshProUGUI textoSemilla;

    [Header("Conexiones")]
    public ControlTactil controlTactil;

    [Header("Base de Datos")]
    public List<DatosCultivo> baseDeDatosSemillas;

    private List<DatosCultivo> semillasDisponibles = new List<DatosCultivo>();
    private int indiceActual = 0;

    public void AbrirSelector()
    {
        panelSelector.SetActive(true);
        ActualizarLista();
    }

    public void CerrarSelector()
    {
        panelSelector.SetActive(false);
        controlTactil.semillaSeleccionada = null;
    }

    public void ActualizarLista()
    {
        semillasDisponibles.Clear();

        foreach (DatosCultivo semilla in baseDeDatosSemillas)
        {
            // Comprobación de seguridad: Si el ID está vacío, te avisará en la consola
            if (string.IsNullOrEmpty(semilla.idCultivo))
            {
                Debug.LogError($"¡OJO! El cultivo {semilla.name} NO TIENE ID en el Inspector.");
                continue;
            }

            if (GameManager.instancia.inventarioSemillas.ContainsKey(semilla.idCultivo) &&
                GameManager.instancia.inventarioSemillas[semilla.idCultivo] > 0)
            {
                semillasDisponibles.Add(semilla);
            }
        }

        if (semillasDisponibles.Count > 0)
        {
            indiceActual = 0;
            MostrarSemillaEnPantalla();
        }
        else
        {
            if (imagenSemillaUI != null)
            {
                imagenSemillaUI.sprite = null;
                imagenSemillaUI.color = new Color(0, 0, 0, 0); // Invisible si no hay nada
            }
            if (textoSemilla != null) textoSemilla.text = "Sin Semillas";
            controlTactil.semillaSeleccionada = null;
        }
    }

    public void SiguienteSemilla()
    {
        if (semillasDisponibles.Count == 0) return;
        indiceActual++;
        if (indiceActual >= semillasDisponibles.Count) indiceActual = 0;
        MostrarSemillaEnPantalla();
    }

    public void AnteriorSemilla()
    {
        if (semillasDisponibles.Count == 0) return;
        indiceActual--;
        if (indiceActual < 0) indiceActual = semillasDisponibles.Count - 1;
        MostrarSemillaEnPantalla();
    }

    private void MostrarSemillaEnPantalla()
    {
        if (imagenSemillaUI == null || textoSemilla == null) return;

        DatosCultivo semillaElegida = semillasDisponibles[indiceActual];

        // --- CAMBIO: Ahora mostramos el icono del fruto final ---
        imagenSemillaUI.sprite = semillaElegida.iconoInventario;
        imagenSemillaUI.color = Color.white;

        int cantidad = GameManager.instancia.inventarioSemillas[semillaElegida.idCultivo];
        textoSemilla.text = $"{semillaElegida.nombreCultivo} (x{cantidad})";

        controlTactil.semillaSeleccionada = semillaElegida;
    }
}