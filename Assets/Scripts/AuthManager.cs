using UnityEngine;
using TMPro;
using Firebase.Auth;
using UnityEngine.SceneManagement;
using Google;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

public class AuthManager : MonoBehaviour
{
    [Header("Paneles de UI")]
    public GameObject panelLogin;
    public GameObject panelRegistro;
    public GameObject panelRecuperar;

    [Header("Inputs de Login")]
    public TMP_InputField loginEmail;
    public TMP_InputField loginPassword;

    [Header("Inputs de Registro")]
    public TMP_InputField registroEmail;
    public TMP_InputField registroPassword;
    public TMP_InputField registroPasswordConfirm;

    [Header("Inputs de Recuperar")]
    public TMP_InputField recuperarEmail;

    [Header("Avisos en Pantalla")]
    public TextMeshProUGUI textoAvisos;

    [Header("Configuración")]
    public string nombreEscenaGranja = "01_Granja";

    [Tooltip("Pega aquí el 'Web client ID' de Firebase")]
    public string webClientId = "";

    // ¡NUEVO! Static para que no muera al cambiar a la granja
    private static FirebaseAuth auth;

    void Start()
    {
        GameManager.modoAdministrador = false;
        textoAvisos.text = "";
        if (auth == null) auth = FirebaseAuth.DefaultInstance;

        ConfigurarGoogle();

        if (auth.CurrentUser != null)
        {
            textoAvisos.text = "Cargando tu partida...";
            EntrarAlJuego();
        }
        else
        {
            MostrarPantallaLogin();
        }
    }

    private void ConfigurarGoogle()
    {
        GoogleSignIn.Configuration = new GoogleSignInConfiguration
        {
            RequestIdToken = true,
            WebClientId = webClientId,
            RequestEmail = true
        };
    }

    public void Boton_IniciarSesionGoogle()
    {
        // ¡NUEVO! Forzamos el cierre de cualquier sesión residual en el instante en que pulsas el botón
        if (GoogleSignIn.DefaultInstance != null)
        {
            GoogleSignIn.DefaultInstance.SignOut();
        }

        textoAvisos.text = "Abriendo Google...";

        GoogleSignIn.DefaultInstance.SignIn().ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                UnityMainThreadDispatcher.Instance().Enqueue(() => {
                    textoAvisos.text = "Login de Google cancelado.";
                });
                return;
            }

            string idToken = task.Result.IdToken;
            Credential credential = GoogleAuthProvider.GetCredential(idToken, null);

            auth.SignInWithCredentialAsync(credential).ContinueWith(authTask =>
            {
                if (authTask.IsCanceled || authTask.IsFaulted)
                {
                    UnityMainThreadDispatcher.Instance().Enqueue(() => {
                        textoAvisos.text = "Error al conectar Google con el juego.";
                    });
                    return;
                }

                UnityMainThreadDispatcher.Instance().Enqueue(EntrarAlJuego);
            });
        });
    }

    public void MostrarPantallaLogin()
    {
        panelLogin.SetActive(true);
        panelRegistro.SetActive(false);
        panelRecuperar.SetActive(false);
        textoAvisos.text = "";
    }

    public void MostrarPantallaRegistro()
    {
        panelLogin.SetActive(false);
        panelRegistro.SetActive(true);
        panelRecuperar.SetActive(false);
        textoAvisos.text = "";
    }

    public void MostrarPantallaRecuperar()
    {
        panelLogin.SetActive(false);
        panelRegistro.SetActive(false);
        panelRecuperar.SetActive(true);
        textoAvisos.text = "";
    }

    public void ToggleVisibilidadLoginPass() { AlternarVisibilidadInput(loginPassword); }
    public void ToggleVisibilidadRegistroPass() { AlternarVisibilidadInput(registroPassword); }
    public void ToggleVisibilidadRegistroPassConfirm() { AlternarVisibilidadInput(registroPasswordConfirm); }

    private void AlternarVisibilidadInput(TMP_InputField input)
    {
        if (input.contentType == TMP_InputField.ContentType.Password)
            input.contentType = TMP_InputField.ContentType.Standard;
        else
            input.contentType = TMP_InputField.ContentType.Password;

        input.ForceLabelUpdate();
    }

    private bool ValidarEmail(string email)
    {
        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }

    private bool ValidarPassword(string password)
    {
        if (password.Length < 8) return false;
        if (!Regex.IsMatch(password, @"[A-Z]")) return false;
        if (!Regex.IsMatch(password, @"[a-z]")) return false;
        if (!Regex.IsMatch(password, @"[0-9]")) return false;
        if (!Regex.IsMatch(password, @"[\W_]")) return false;
        return true;
    }

    public void Boton_IniciarSesion()
    {
        string email = loginEmail.text;
        string pass = loginPassword.text;

        if (email == "admin" && pass == "admin")
        {
            GameManager.modoAdministrador = true;
            EntrarAlJuego();
            return;
        }

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
        {
            textoAvisos.text = "Rellena todos los campos.";
            return;
        }

        textoAvisos.text = "Conectando...";

        auth.SignInWithEmailAndPasswordAsync(email, pass).ContinueWith(task => {
            if (task.IsCanceled || task.IsFaulted)
            {
                UnityMainThreadDispatcher.Instance().Enqueue(() => {
                    textoAvisos.text = "Error: Correo o contraseña incorrectos.";
                });
                return;
            }

            UnityMainThreadDispatcher.Instance().Enqueue(EntrarAlJuego);
        });
    }

    public void Boton_RegistrarCuenta()
    {
        string email = registroEmail.text;
        string pass = registroPassword.text;
        string passConfirm = registroPasswordConfirm.text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(passConfirm))
        {
            textoAvisos.text = "Rellena todos los campos.";
            return;
        }

        if (!ValidarEmail(email))
        {
            textoAvisos.text = "El formato del correo es inválido.";
            return;
        }

        if (pass != passConfirm)
        {
            textoAvisos.text = "Las contraseñas no coinciden.";
            return;
        }

        if (!ValidarPassword(pass))
        {
            textoAvisos.text = "La contraseña debe tener mínimo 8 caracteres, 1 mayúscula, 1 minúscula, 1 número y 1 carácter especial.";
            return;
        }

        textoAvisos.text = "Creando cuenta...";

        auth.CreateUserWithEmailAndPasswordAsync(email, pass).ContinueWith(task => {
            if (task.IsCanceled || task.IsFaulted)
            {
                UnityMainThreadDispatcher.Instance().Enqueue(() => {
                    textoAvisos.text = "Error al registrarse. ¿El correo ya existe?";
                });
                return;
            }

            UnityMainThreadDispatcher.Instance().Enqueue(EntrarAlJuego);
        });
    }

    public void Boton_RecuperarContraseña()
    {
        string email = recuperarEmail.text;

        if (string.IsNullOrEmpty(email))
        {
            textoAvisos.text = "Pon un correo electrónico.";
            return;
        }

        textoAvisos.text = "Enviando correo...";

        auth.SendPasswordResetEmailAsync(email).ContinueWith(task => {
            if (task.IsCanceled || task.IsFaulted)
            {
                UnityMainThreadDispatcher.Instance().Enqueue(() => {
                    textoAvisos.text = "Error al enviar el correo.";
                });
                return;
            }

            UnityMainThreadDispatcher.Instance().Enqueue(() => {
                textoAvisos.text = "¡Correo enviado! Revisa tu bandeja.";
                Invoke("MostrarPantallaLogin", 2f);
            });
        });
    }

    private void EntrarAlJuego()
    {
        SceneManager.LoadScene(nombreEscenaGranja);
    }
}



