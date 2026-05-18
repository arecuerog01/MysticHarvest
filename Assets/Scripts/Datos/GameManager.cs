using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    [Header("Base De Datos Completa")]
    [Tooltip("Arrastra aquí TODOS los DatosCultivo del juego")]
    public List<DatosCultivo> baseDeDatosCultivos = new List<DatosCultivo>();

    [Header("Economía")]
    public int dineroActual = 100;

    // --- CAMBIO AQUÍ: Ahora es una lista para poner todos los textos que quieras ---
    public List<TextMeshProUGUI> textosDinero = new List<TextMeshProUGUI>();

    public Dictionary<DatosCultivo, int> inventarioCosechas = new Dictionary<DatosCultivo, int>();
    public Dictionary<string, int> inventarioSemillas = new Dictionary<string, int>();

    public static bool modoAdministrador = false;

    public void ActivarModoAdministrador()
    {
        dineroActual = 1000000;
        inventarioCosechas.Clear();
        inventarioSemillas.Clear();
        
        foreach (var cultivo in baseDeDatosCultivos)
        {
            inventarioCosechas[cultivo] = 1000000;
            inventarioSemillas[cultivo.idCultivo] = 1000000;
        }
        ActualizarTextoDinero();
    }

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        ActualizarTextoDinero();
    }

    public void SumarDinero(int cantidad)
    {
        dineroActual += cantidad;
        ActualizarTextoDinero();
    }

    public bool GastarDinero(int cantidad)
    {
        if (dineroActual >= cantidad)
        {
            dineroActual -= cantidad;
            ActualizarTextoDinero();
            return true;
        }
        return false;
    }

    public bool GastarMaterial(DatosCultivo material, int cantidad)
    {
        if (inventarioCosechas.ContainsKey(material) && inventarioCosechas[material] >= cantidad)
        {
            inventarioCosechas[material] -= cantidad;
            if (inventarioCosechas[material] <= 0) inventarioCosechas.Remove(material);
            return true;
        }
        return false;
    }

    // --- CAMBIO AQUÍ: Actualizamos todos los textos de la lista a la vez ---
    private void ActualizarTextoDinero()
    {
        foreach (TextMeshProUGUI texto in textosDinero)
        {
            // Comprobamos que el hueco no esté vacío antes de escribir
            if (texto != null)
            {
                texto.text = "Oro: " + dineroActual;
            }
        }
    }

    public bool GastarSemilla(string idCultivo)
    {
        if (inventarioSemillas.ContainsKey(idCultivo) && inventarioSemillas[idCultivo] > 0)
        {
            inventarioSemillas[idCultivo]--;
            SelectorSemillas selector = FindObjectOfType<SelectorSemillas>();
            if (selector != null && selector.panelSelector.activeSelf) selector.ActualizarLista();
            return true;
        }
        return false;
    }

    public void GuardarEnMochila(DatosCultivo cultivo, int cantidad)
    {
        if (inventarioCosechas.ContainsKey(cultivo))
            inventarioCosechas[cultivo] += cantidad;
        else
            inventarioCosechas.Add(cultivo, cantidad);
    }

    public bool GastarRecurso(DatosCultivo recurso, int cantidad) { return GastarMaterial(recurso, cantidad); }
    public void AadirRecurso(DatosCultivo recurso, int cantidad) { GuardarEnMochila(recurso, cantidad); }

    // ==========================================
    // HERRAMIENTAS PARA FIREBASE
    // ==========================================

    public DatosCultivo ObtenerDatosCultivo(string id)
    {
        return baseDeDatosCultivos.Find(c => c.idCultivo == id);
    }

    // Convierte el inventario a un formato que la nube entiende (Textos)
    public Dictionary<string, int> SerializarInventarioCosechas()
    {
        Dictionary<string, int> inventarioSerializado = new Dictionary<string, int>();
        foreach (var item in inventarioCosechas)
        {
            inventarioSerializado[item.Key.idCultivo] = item.Value;
        }
        return inventarioSerializado;
    }

    // Vuelve a convertir el formato de la nube al formato del juego
    public void DeserializarInventarioCosechas(Dictionary<string, object> datosDescargados)
    {
        inventarioCosechas.Clear();
        foreach (var item in datosDescargados)
        {
            DatosCultivo cultivo = ObtenerDatosCultivo(item.Key);
            if (cultivo != null)
            {
                inventarioCosechas[cultivo] = int.Parse(item.Value.ToString());
            }
        }
    }
}
