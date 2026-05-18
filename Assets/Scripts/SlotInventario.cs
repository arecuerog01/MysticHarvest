using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SlotInventario : MonoBehaviour
{
    [Header("Conexiones Visuales")]
    public Image iconoRecurso;
    public TextMeshProUGUI textoNombre;
    public TextMeshProUGUI textoCantidad;

    // Esta función recibe los datos y pinta el slot
    public void ConfigurarSlot(Sprite dibujo, string nombre, int cantidad)
    {
        iconoRecurso.sprite = dibujo;
        textoNombre.text = nombre;
        textoCantidad.text = "x" + cantidad.ToString();

        // Evitamos que los sprites Pixel Art se tinten de colores raros
        iconoRecurso.color = Color.white;
    }
}