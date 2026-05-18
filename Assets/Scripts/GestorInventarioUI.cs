using UnityEngine;
using System.Collections.Generic;

public class GestorInventarioUI : MonoBehaviour
{
    [Header("Menús y Botones")]
    public GameObject panelInventario;
    public GameObject botonMochilaEnPantalla;

    [Header("El Contenedor de Slots")]
    public Transform contenedorSlots;   // Arrastra aquí el objeto "ContenedorSlots"

    // Aquí guardaremos tus 17 huecos fijos automáticamente al empezar
    private SlotInventario[] arrayDeSlots;

    void Start()
    {
        // Nos aseguramos de empezar con el menú cerrado y el botón visible
        if (panelInventario != null) panelInventario.SetActive(false);
        if (botonMochilaEnPantalla != null) botonMochilaEnPantalla.SetActive(true);

        // MÁGIA: Al iniciar el juego, buscamos los 17 slots que has duplicado a mano 
        // y los metemos en nuestra lista para usarlos luego sin gastar memoria.
        if (contenedorSlots != null)
        {
            // El 'true' es para que también detecte los slots aunque estén apagados
            arrayDeSlots = contenedorSlots.GetComponentsInChildren<SlotInventario>(true);
        }
    }

    // Llama a esto desde el OnClick del Botón de la Mochila
    public void AbrirInventario()
    {
        if (panelInventario != null) panelInventario.SetActive(true);
        if (botonMochilaEnPantalla != null) botonMochilaEnPantalla.SetActive(false);

        ActualizarVistaInventario();
    }

    // Llama a esto desde el OnClick de la "X" del panel
    public void CerrarInventario()
    {
        if (panelInventario != null) panelInventario.SetActive(false);
        if (botonMochilaEnPantalla != null) botonMochilaEnPantalla.SetActive(true);
    }

    private void ActualizarVistaInventario()
    {
        if (GameManager.instancia == null || arrayDeSlots == null) return;

        // 1. LIMPIEZA: En lugar de destruir, simplemente APAGAMOS los 17 huecos
        foreach (SlotInventario slot in arrayDeSlots)
        {
            slot.gameObject.SetActive(false);
        }

        // 2. RELLENADO: Leemos la mochila real y encendemos solo los huecos necesarios
        int indiceHueco = 0; // Esto nos dirá en qué hueco (del 0 al 16) estamos escribiendo

        foreach (var item in GameManager.instancia.inventarioCosechas)
        {
            DatosCultivo datos = item.Key;
            int cantidadQueTengo = item.Value;

            // Solo mostramos cosas de las que tengamos al menos 1
            if (cantidadQueTengo > 0)
            {
                // Comprobamos que no nos hayamos quedado sin huecos (por si acaso)
                if (indiceHueco < arrayDeSlots.Length)
                {
                    // ¡Encendemos el hueco!
                    arrayDeSlots[indiceHueco].gameObject.SetActive(true);

                    // Le inyectamos los datos visuales
                    arrayDeSlots[indiceHueco].ConfigurarSlot(datos.iconoInventario, datos.nombreCultivo, cantidadQueTengo);

                    // Pasamos al siguiente hueco para el próximo objeto
                    indiceHueco++;
                }
                else
                {
                    Debug.LogWarning("¡Tienes más tipos de objetos que huecos en la mochila!");
                }
            }
        }
    }
}