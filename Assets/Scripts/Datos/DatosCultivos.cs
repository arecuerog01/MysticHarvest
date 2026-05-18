using UnityEngine;

[CreateAssetMenu(fileName = "NuevoCultivo", menuName = "Granja/Datos Cultivo")]
public class DatosCultivo : ScriptableObject
{
    [Header("Identidad")]
    public string idCultivo;
    public string nombreCultivo; // Ej: "Trigo"

    [Header("Visuales en la Granja (Pixel Art)")]
    [Tooltip("El dibujo del brote pequeño recién plantado")]
    public Sprite spriteFase1_Creciendo;

    [Tooltip("El dibujo de la planta grande lista para recoger")]
    public Sprite spriteFase2_Listo;

    [Tooltip("El icono que aparecerá dentro del inventario/mochila")]
    public Sprite iconoInventario;

    [Header("Configuración Base")]
    [Tooltip("Dinero que te cuesta comprar una semilla en la tienda")]
    public int precioCompraSemilla = 2; // NUEVA VARIABLE AÑADIDA

    [Tooltip("Tiempo en segundos que tarda en crecer")]
    public float tiempoBaseCrecimiento = 10f;

    [Tooltip("Dinero que te dan al vender uno")]
    public int precioVentaBase = 5;

    [Header("Producción y RNG (Aleatoriedad)")]
    public int cantidadMinima = 1;
    public int cantidadMaxima = 3; // Podrás sacar entre 1 y 3 trigos

    [Range(0, 100)]
    [Tooltip("Probabilidad % de recuperar la semilla al cosechar")]
    public float probabilidadSemilla = 10f; // 10% de chance
}
