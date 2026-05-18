using UnityEngine;
using UnityEngine.EventSystems;

public class JoystickMovil : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
{
    private RectTransform fondo;
    private RectTransform palanquita;

    // Hacia dónde apunta el joystick
    public Vector2 direccionEntrada;

    void Start()
    {
        fondo = GetComponent<RectTransform>();
        palanquita = transform.GetChild(0).GetComponent<RectTransform>();
    }

    // Cuando arrastramos el dedo (o el ratón)
    public void OnDrag(PointerEventData eventData)
    {
        Vector2 posicionLocal;
        // Calculamos dónde está el dedo respecto al fondo del joystick
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(fondo, eventData.position, eventData.pressEventCamera, out posicionLocal))
        {
            // --- CORRECCIÓN DE CALIBRACIÓN (Matemática Táctica) ---
            // 1. Normalizamos dividiendo por el tamaño (da rango 0 a 1)
            posicionLocal.x = (posicionLocal.x / fondo.sizeDelta.x);
            posicionLocal.y = (posicionLocal.y / fondo.sizeDelta.y);

            // 2. MAGIA: Al multiplicar por 2 y restar 1, convertimos el rango (0 a 1)
            // en un rango perfecto de (-1 a 1), donde el centro es exactamente 0.
            direccionEntrada = new Vector2(posicionLocal.x * 2 - 1, posicionLocal.y * 2 - 1);

            // Limitamos la fuerza máxima (constraint)
            direccionEntrada = (direccionEntrada.magnitude > 1.0f) ? direccionEntrada.normalized : direccionEntrada;

            // Movemos visualmente la palanquita (calibrado)
            // Dividimos por 2 para que el máximo sea justo el borde del fondo
            palanquita.anchoredPosition = new Vector2(
                direccionEntrada.x * (fondo.sizeDelta.x / 2f),
                direccionEntrada.y * (fondo.sizeDelta.y / 2f)
            );
        }
    }

    // Cuando tocamos por primera vez
    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    // Al soltar
    public void OnPointerUp(PointerEventData eventData)
    {
        direccionEntrada = Vector2.zero;
        palanquita.anchoredPosition = Vector2.zero; // Vuelve al centro
    }
}