using UnityEngine;
using Firebase.Auth;
using Firebase.Extensions;
using UnityEngine.SceneManagement;
using Google;

public class GestorOpciones : MonoBehaviour
{
    public static GestorOpciones instancia;

    [Header("Configuración Sesión")]
    public string nombreEscenaLogin = "00_Login";

    [Header("Menú de Ajustes")]
    public GameObject panelAjustes;

    [Header("Música de Fondo")]
    public AudioSource fuenteMusica;
    public bool musicaEncendida = true;

    [Header("Guía / Tutorial")]
    public GameObject panelGuia;
    public GameObject[] paginasGuia;
    public GameObject botonAnterior;
    public GameObject botonSiguiente;
    private int paginaActual = 0;

    [Header("Panel Primera Vez")]
    public GameObject panelBienvenida;

    [Header("Pantalla de Carga")]
    public GameObject pantallaCarga;

    void Awake()
    {
        // Solo nos convertimos en la instancia oficial si tenemos las variables asignadas.
        // Esto ignora copias vacías hechas por error en otros GameObjects.
        if (pantallaCarga != null || panelBienvenida != null)
        {
            instancia = this;
        }
    }

    void Start()
    {
        if (pantallaCarga != null) pantallaCarga.SetActive(true); // Bloquea la visión

        if (panelAjustes != null) panelAjustes.SetActive(false);
        if (panelGuia != null) panelGuia.SetActive(false);
        if (panelBienvenida != null) panelBienvenida.SetActive(false);
        if (fuenteMusica != null) musicaEncendida = fuenteMusica.isPlaying;
    }

    public void MostrarBienvenida()
    {
        if (panelBienvenida != null) panelBienvenida.SetActive(true);
    }

    public void CerrarBienvenida()
    {
        if (panelBienvenida != null) panelBienvenida.SetActive(false);

        FirebaseManager fbManager = FindObjectOfType<FirebaseManager>();
        if (fbManager != null)
        {
            fbManager.tutorialVisto = true;
            fbManager.GuardarPartida();
        }
    }

    public void OcultarPantallaCarga()
    {
        if (pantallaCarga != null) pantallaCarga.SetActive(false);
    }

    public void AbrirAjustes() { if (panelAjustes != null) panelAjustes.SetActive(true); }
    public void CerrarAjustes() { if (panelAjustes != null) panelAjustes.SetActive(false); }

    public void AlternarMusica()
    {
        if (fuenteMusica != null)
        {
            musicaEncendida = !musicaEncendida;
            if (musicaEncendida) fuenteMusica.Play();
            else fuenteMusica.Pause();

            FirebaseManager fbManager = FindObjectOfType<FirebaseManager>();
            if (fbManager != null) fbManager.GuardarPartida();
        }
    }

    public void AbrirGuia()
    {
        if (panelGuia != null)
        {
            panelGuia.SetActive(true);
            paginaActual = 0;
            ActualizarPaginasVisuales();
        }
    }

    public void CerrarGuia() { if (panelGuia != null) panelGuia.SetActive(false); }
    public void PaginaSiguiente() { if (paginaActual < paginasGuia.Length - 1) { paginaActual++; ActualizarPaginasVisuales(); } }
    public void PaginaAnterior() { if (paginaActual > 0) { paginaActual--; ActualizarPaginasVisuales(); } }

    private void ActualizarPaginasVisuales()
    {
        for (int i = 0; i < paginasGuia.Length; i++) { if (paginasGuia[i] != null) paginasGuia[i].SetActive(i == paginaActual); }
        if (botonAnterior != null) botonAnterior.SetActive(paginaActual > 0);
        if (botonSiguiente != null) botonSiguiente.SetActive(paginaActual < paginasGuia.Length - 1);
    }

    public void CerrarSesion()
    {
        FirebaseManager fbManager = FindObjectOfType<FirebaseManager>();
        if (fbManager != null)
        {
            if (pantallaCarga != null) pantallaCarga.SetActive(true);
            fbManager.GuardarPartida().ContinueWithOnMainThread(task => {
                EjecutarCierreSesion();
            });
        }
        else
        {
            EjecutarCierreSesion();
        }
    }

    private void EjecutarCierreSesion()
    {
        FirebaseAuth auth = FirebaseAuth.DefaultInstance;
        if (auth.CurrentUser != null) auth.SignOut();

        try { if (GoogleSignIn.DefaultInstance != null) GoogleSignIn.DefaultInstance.SignOut(); }
        catch (System.Exception) { }

        GameManager gm = FindObjectOfType<GameManager>();
        if (gm != null) Destroy(gm.gameObject);

        SceneManager.LoadScene(nombreEscenaLogin);
    }
}
