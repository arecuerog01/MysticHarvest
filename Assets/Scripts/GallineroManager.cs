using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class GallineroManager : MonoBehaviour
{
    [Header("Identificador de Guardado")]
    public string idUnico;

    [Header("Objetos (ScriptableObjects)")]
    public DatosCultivo comidaRequerida;
    public DatosCultivo huevoProducido;

    [Header("Configuracion del Gallinero")]
    public int maxGallinas = 10;
    public float velocidadAnadirComida = 0.2f;

    [Header("Economia y Tiempos")]
    public int precioBaseGallina = 50;
    public int aumentoPrecioPorGallina = 10;
    public float tiempoProduccionBase = 5f;
    public float reduccionTiempoPorGallina = 0.3f;

    [Header("Estado Actual")]
    public int gallinasActuales = 0;
    public int comidaEnComedero = 0;
    public int huevosListos = 0;

    [Header("Cables Visuales")]
    public TextMeshProUGUI textoUI;
    public GameObject gallinaPrefab;
    public Transform puntoDeAparicion;

    private Coroutine rutinaAadirComida;
    private List<GameObject> gallinasFisicas = new List<GameObject>();

    private void Start()
    {
        ActualizarTexto();
        StartCoroutine(RutinaVidaGallinas());
    }

    public void IniciarAccion(BotonGallinero.AccionBoton accion)
    {
        if (accion == BotonGallinero.AccionBoton.Comprar) ComprarGallina();
        else if (accion == BotonGallinero.AccionBoton.Comida)
        {
            if (rutinaAadirComida == null)
                rutinaAadirComida = StartCoroutine(RutinaAadirComidaContinua());
        }
        else if (accion == BotonGallinero.AccionBoton.Recoger) RecogerHuevos();
    }

    public void DetenerAccion(BotonGallinero.AccionBoton accion)
    {
        if (accion == BotonGallinero.AccionBoton.Comida && rutinaAadirComida != null)
        {
            StopCoroutine(rutinaAadirComida);
            rutinaAadirComida = null;
        }
    }

    void ComprarGallina()
    {
        if (gallinasActuales >= maxGallinas) return;

        int costeActual = precioBaseGallina + (gallinasActuales * aumentoPrecioPorGallina);

        if (GameManager.instancia.GastarDinero(costeActual))
        {
            gallinasActuales++;
            InstanciarGallinaVisual();
            ActualizarTexto();
        }
    }

    IEnumerator RutinaAadirComidaContinua()
    {
        while (true)
        {
            if (GameManager.instancia.GastarRecurso(comidaRequerida, 1))
            {
                comidaEnComedero++;
                ActualizarTexto();
            }
            yield return new WaitForSeconds(velocidadAnadirComida);
        }
    }

    IEnumerator RutinaVidaGallinas()
    {
        while (true)
        {
            if (gallinasActuales > 0 && comidaEnComedero > 0)
            {
                // El ciclo produce de 1 en 1. 
                // El tiempo total es el tiempo base menos la reduccion configurada en el inspector por cada gallina.
                // Ejemplo: 15s - (10 gallinas * 0.3s) = 12s de espera para el ciclo.
                float tiempo = tiempoProduccionBase - (gallinasActuales * reduccionTiempoPorGallina);

                if (tiempo < 0.2f) tiempo = 0.2f;

                yield return new WaitForSeconds(tiempo);

                comidaEnComedero--;
                huevosListos++;
                ActualizarTexto();
            }
            else
            {
                yield return new WaitForSeconds(1f);
            }
        }
    }

    void RecogerHuevos()
    {
        if (huevosListos > 0)
        {
            GameManager.instancia.AadirRecurso(huevoProducido, huevosListos);
            huevosListos = 0;
            ActualizarTexto();
        }
    }

    void ActualizarTexto()
    {
        if (textoUI == null) return;

        int costeActual = precioBaseGallina + (gallinasActuales * aumentoPrecioPorGallina);

        textoUI.text = $"Animales: {gallinasActuales}/{maxGallinas}\n" +
                       $"Comida: {comidaEnComedero}\n" +
                       $"Productos: {huevosListos}\n" +
                       $"Comprar Animal: {costeActual} Oro";
    }

    void InstanciarGallinaVisual()
    {
        if (gallinaPrefab != null && puntoDeAparicion != null)
        {
            float offsetX = Random.Range(-1.5f, 1.5f);
            float offsetY = Random.Range(-1.5f, 1.5f);
            Vector3 pos = puntoDeAparicion.position + new Vector3(offsetX, offsetY, 0);

            GameObject nuevaGallina = Instantiate(gallinaPrefab, pos, Quaternion.identity);

            // ASIGNAR EL CORRAL PARA QUE SE MUEVA
            MovimientoAnimal mov = nuevaGallina.GetComponent<MovimientoAnimal>();
            if (mov != null)
            {
                mov.miCasa = this.transform; // Asume que LimitesCorral es hijo de GallineroManager
            }

            gallinasFisicas.Add(nuevaGallina);
        }
    }

    public Dictionary<string, object> GuardarEstado()
    {
        return new Dictionary<string, object>
        {
            { "animales", gallinasActuales },
            { "comida", comidaEnComedero },
            { "productos", huevosListos }
        };
    }

    public void CargarEstado(Dictionary<string, object> estado)
    {
        gallinasActuales = int.Parse(estado["animales"].ToString());
        comidaEnComedero = int.Parse(estado["comida"].ToString());
        huevosListos = int.Parse(estado["productos"].ToString());

        ActualizarTexto();

        foreach (var g in gallinasFisicas) Destroy(g);
        gallinasFisicas.Clear();

        for (int i = 0; i < gallinasActuales; i++)
        {
            InstanciarGallinaVisual();
        }
    }
}
