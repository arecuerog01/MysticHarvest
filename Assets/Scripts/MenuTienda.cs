using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq; // Necesario para trabajar con Diccionarios fácilmente

public class MenuTienda : MonoBehaviour
{
    [Header("Base de Datos Global")]
    public List<DatosCultivo> todosLosCultivos; // Arrastra aquí TODOS tus ScriptableObjects

    [Header("--- ZONA COMPRAR ---")]
    public Image imgCompra;
    public TextMeshProUGUI txtNombrePrecioCompra;
    public TextMeshProUGUI txtCantidadCompra;
    private int indiceCompra = 0;
    private int cantidadCompra = 1;

    [Header("--- ZONA VENDER ---")]
    public Image imgVenta;
    public TextMeshProUGUI txtNombrePrecioVenta;
    public TextMeshProUGUI txtCantidadVenta;
    public GameObject panelSinObjetosVenta; // Un mensajito por si no tienes nada que vender

    // Lista temporal de lo que tienes en la mochila para poder navegar por ella
    private List<DatosCultivo> cultivosParaVender = new List<DatosCultivo>();
    private int indiceVenta = 0;
    private int cantidadVenta = 1;

    void OnEnable()
    {
        // Cada vez que se abre la tienda, reseteamos todo a 1 y actualizamos
        cantidadCompra = 1;
        cantidadVenta = 1;
        ActualizarVistaCompra();
        ActualizarListaVentas();
    }

    // ==========================================
    // SECCIÓN: COMPRAR SEMILLAS
    // ==========================================

    public void CambiarItemCompra(int direccion) // Ponle -1 al botón Izq y 1 al botón Der
    {
        indiceCompra += direccion;
        if (indiceCompra < 0) indiceCompra = todosLosCultivos.Count - 1;
        if (indiceCompra >= todosLosCultivos.Count) indiceCompra = 0;

        cantidadCompra = 1; // Reseteamos la cantidad al cambiar de item
        ActualizarVistaCompra();
    }

    public void ModificarCantidadCompra(int cantidad) // -1 o +1
    {
        cantidadCompra += cantidad;
        if (cantidadCompra < 1) cantidadCompra = 1;
        ActualizarVistaCompra();
    }

    private void ActualizarVistaCompra()
    {
        DatosCultivo semilla = todosLosCultivos[indiceCompra];

        // --- CAMBIO: Ahora mostramos el icono del producto final ---
        imgCompra.sprite = semilla.iconoInventario;
        imgCompra.color = Color.white;

        // CAMBIO: Usamos la nueva variable precioCompraSemilla en lugar de multiplicar el precioVentaBase
        int costoTotal = semilla.precioCompraSemilla * cantidadCompra;

        // --- CAMBIO: Le añadimos "Semilla de " antes del nombre ---
        txtNombrePrecioCompra.text = $"Semilla de {semilla.nombreCultivo}\nCosto: {costoTotal} Oro";

        txtCantidadCompra.text = cantidadCompra.ToString();
    }

    public void BotonComprarConfirmar()
    {
        DatosCultivo semilla = todosLosCultivos[indiceCompra];

        // CAMBIO: Usamos la nueva variable precioCompraSemilla
        int costoTotal = semilla.precioCompraSemilla * cantidadCompra;

        if (GameManager.instancia.GastarDinero(costoTotal))
        {
            // Importante: Usamos semilla.idCultivo como llave única
            if (!GameManager.instancia.inventarioSemillas.ContainsKey(semilla.idCultivo))
                GameManager.instancia.inventarioSemillas[semilla.idCultivo] = 0;

            GameManager.instancia.inventarioSemillas[semilla.idCultivo] += cantidadCompra;

            Debug.Log($"¡Compraste {cantidadCompra} de {semilla.idCultivo}!");
            ActualizarVistaCompra();
        }
    }

    // ==========================================
    // SECCIÓN: VENDER COSECHAS
    // ==========================================

    private void ActualizarListaVentas()
    {
        cultivosParaVender.Clear();
        // Leemos la mochila del GameManager
        foreach (var item in GameManager.instancia.inventarioCosechas)
        {
            if (item.Value > 0) cultivosParaVender.Add(item.Key);
        }

        if (cultivosParaVender.Count > 0)
        {
            indiceVenta = 0;
            cantidadVenta = 1;
            ActualizarVistaVenta();
            // Mostrar los botones de venta
        }
        else
        {
            // Apagar vista de venta si no hay nada
            txtNombrePrecioVenta.text = "No tienes nada para vender.";
            imgVenta.sprite = null;
            imgVenta.color = new Color(0, 0, 0, 0); // Lo hacemos invisible
        }
    }

    public void CambiarItemVenta(int direccion)
    {
        if (cultivosParaVender.Count == 0) return;

        indiceVenta += direccion;
        if (indiceVenta < 0) indiceVenta = cultivosParaVender.Count - 1;
        if (indiceVenta >= cultivosParaVender.Count) indiceVenta = 0;

        cantidadVenta = 1;
        ActualizarVistaVenta();
    }

    public void ModificarCantidadVenta(int cantidad)
    {
        if (cultivosParaVender.Count == 0) return;

        DatosCultivo cultivoActual = cultivosParaVender[indiceVenta];
        int maximoQueTengo = GameManager.instancia.inventarioCosechas[cultivoActual];

        cantidadVenta += cantidad;
        if (cantidadVenta < 1) cantidadVenta = 1;
        if (cantidadVenta > maximoQueTengo) cantidadVenta = maximoQueTengo; // El tope es lo que tienes

        ActualizarVistaVenta();
    }

    public void BotonVentaMaximo()
    {
        if (cultivosParaVender.Count == 0) return;
        DatosCultivo cultivoActual = cultivosParaVender[indiceVenta];
        cantidadVenta = GameManager.instancia.inventarioCosechas[cultivoActual];
        ActualizarVistaVenta();
    }

    private void ActualizarVistaVenta()
    {
        if (cultivosParaVender.Count == 0) return;

        DatosCultivo cultivo = cultivosParaVender[indiceVenta];

        // --- CAMBIO PARA PIXEL ART ---
        // Mostramos el icono del inventario para vender
        imgVenta.sprite = cultivo.iconoInventario;
        imgVenta.color = Color.white; // Reseteamos el color a blanco para no tintar el dibujo

        int gananciaTotal = cultivo.precioVentaBase * cantidadVenta;

        txtNombrePrecioVenta.text = $"{cultivo.nombreCultivo} (Tienes {GameManager.instancia.inventarioCosechas[cultivo]})\nGanancia: +{gananciaTotal} Oro";
        txtCantidadVenta.text = cantidadVenta.ToString();
    }

    public void BotonVenderConfirmar()
    {
        if (cultivosParaVender.Count == 0) return;

        DatosCultivo cultivo = cultivosParaVender[indiceVenta];
        int gananciaTotal = cultivo.precioVentaBase * cantidadVenta;

        // Sumamos dinero
        GameManager.instancia.SumarDinero(gananciaTotal);
        // Restamos del inventario
        GameManager.instancia.inventarioCosechas[cultivo] -= cantidadVenta;

        // Si nos quedamos a 0, limpiamos ese slot
        if (GameManager.instancia.inventarioCosechas[cultivo] <= 0)
        {
            GameManager.instancia.inventarioCosechas.Remove(cultivo);
        }

        Debug.Log($"¡Vendiste {cantidadVenta} {cultivo.nombreCultivo} por {gananciaTotal}!");
        ActualizarListaVentas(); // Recarga la lista por si vendimos todo de un tipo
    }
}
