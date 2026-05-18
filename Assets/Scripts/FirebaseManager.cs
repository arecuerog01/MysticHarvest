using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase;
using Firebase.Firestore;
using Firebase.Extensions;
using Firebase.Auth;
using System.Threading.Tasks;

public class FirebaseManager : MonoBehaviour
{
    private static FirebaseFirestore db;
    private static FirebaseAuth auth;

    public bool tutorialVisto = false;

    IEnumerator Start()
    {
        if (GameManager.modoAdministrador)
        {
            yield return new WaitForSeconds(0.1f);
            CargarPartida();
            yield break;
        }

        var dependencyTask = FirebaseApp.CheckAndFixDependenciesAsync();
        yield return new WaitUntil(() => dependencyTask.IsCompleted);

        if (dependencyTask.Result != DependencyStatus.Available) yield break;

        if (auth == null) auth = FirebaseAuth.DefaultInstance;
        if (db == null) db = FirebaseFirestore.DefaultInstance;

        int intentos = 0;
        while (auth.CurrentUser == null && intentos < 20)
        {
            yield return new WaitForSeconds(0.1f);
            intentos++;
        }

        CargarPartida();
        StartCoroutine(RutinaGuardadoAutomatico());
    }

    IEnumerator RutinaGuardadoAutomatico()
    {
        while (true)
        {
            yield return new WaitForSeconds(120f);
            GuardarPartida();
        }
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (GameManager.modoAdministrador) return;
        if (pauseStatus) GuardarPartida();
    }

    private void OnApplicationQuit()
    {
        if (GameManager.modoAdministrador) return;
        var task = GuardarPartida();
        task.Wait(2000);
    }

    public Task GuardarPartida()
    {
        if (GameManager.modoAdministrador) return Task.CompletedTask;

        if (auth == null) auth = FirebaseAuth.DefaultInstance;
        if (db == null) db = FirebaseFirestore.DefaultInstance;

        if (auth == null || auth.CurrentUser == null) return Task.CompletedTask;

        string userId = auth.CurrentUser.UserId;
        DocumentReference userDoc = db.Collection("Usuarios").Document(userId);

        Dictionary<string, object> estadoParcelas = new Dictionary<string, object>();
        foreach (var p in FindObjectsOfType<Parcela>(true))
            if (!string.IsNullOrEmpty(p.idUnico)) estadoParcelas[p.idUnico] = p.GuardarEstado();

        Dictionary<string, object> estadoGens = new Dictionary<string, object>();
        foreach (var g in FindObjectsOfType<GeneradorManager>(true))
            if (!string.IsNullOrEmpty(g.idUnico)) estadoGens[g.idUnico] = g.GuardarEstado();

        Dictionary<string, object> estadoMenas = new Dictionary<string, object>();
        foreach (var m in FindObjectsOfType<MenaMineral>(true))
            if (!string.IsNullOrEmpty(m.idUnico)) estadoMenas[m.idUnico] = m.GuardarEstado();

        Dictionary<string, object> estadoCops = new Dictionary<string, object>();
        foreach (var c in FindObjectsOfType<GallineroManager>(true))
            if (!string.IsNullOrEmpty(c.idUnico)) estadoCops[c.idUnico] = c.GuardarEstado();

        Dictionary<string, object> estadoDesbl = new Dictionary<string, object>();
        foreach (var d in FindObjectsOfType<Desbloqueable>(true))
            if (!string.IsNullOrEmpty(d.idUnico)) estadoDesbl[d.idUnico] = d.GuardarEstado();

        bool musicaEstado = true;
        if (GestorOpciones.instancia != null) musicaEstado = GestorOpciones.instancia.musicaEncendida;

        Dictionary<string, object> datos = new Dictionary<string, object>
        {
            { "oro", GameManager.instancia != null ? GameManager.instancia.dineroActual : 0 },
            { "semillas", GameManager.instancia != null ? GameManager.instancia.inventarioSemillas : new Dictionary<string, int>() },
            { "cosechas", GameManager.instancia != null ? GameManager.instancia.SerializarInventarioCosechas() : new Dictionary<string, object>() },
            { "parcelas", estadoParcelas },
            { "generadores", estadoGens },
            { "menas", estadoMenas },
            { "gallineros", estadoCops },
            { "desbloqueables", estadoDesbl },
            { "tutorialVisto", tutorialVisto },
            { "musicaEncendida", musicaEstado },
            { "ultimoGuardado", Firebase.Firestore.Timestamp.GetCurrentTimestamp() }
        };

        return userDoc.SetAsync(datos);
    }

    public void CargarPartida()
    {
        if (GameManager.modoAdministrador)
        {
            if (GameManager.instancia != null) GameManager.instancia.ActivarModoAdministrador();
            if (GestorOpciones.instancia != null)
            {
                GestorOpciones.instancia.musicaEncendida = true;
                if (GestorOpciones.instancia.fuenteMusica != null) GestorOpciones.instancia.fuenteMusica.Play();
                GestorOpciones.instancia.OcultarPantallaCarga();
            }
            return;
        }

        if (auth == null) auth = FirebaseAuth.DefaultInstance;
        if (db == null) db = FirebaseFirestore.DefaultInstance;

        if (auth == null || auth.CurrentUser == null) return;

        string userId = auth.CurrentUser.UserId;
        DocumentReference userDoc = db.Collection("Usuarios").Document(userId);

        userDoc.GetSnapshotAsync().ContinueWithOnMainThread(task => {
            if (task.IsFaulted || task.IsCanceled)
            {
                if (GestorOpciones.instancia != null) GestorOpciones.instancia.OcultarPantallaCarga();
                return;
            }

            try
            {
                if (task.Result.Exists)
                {
                    DocumentSnapshot doc = task.Result;
                    Dictionary<string, object> datos = doc.ToDictionary();

                    if (datos.ContainsKey("tutorialVisto"))
                    {
                        tutorialVisto = bool.Parse(datos["tutorialVisto"].ToString());
                        if (!tutorialVisto && GestorOpciones.instancia != null) GestorOpciones.instancia.MostrarBienvenida();
                    }
                    else { tutorialVisto = true; }

                    if (datos.ContainsKey("musicaEncendida"))
                    {
                        bool musicaGuardada = bool.Parse(datos["musicaEncendida"].ToString());
                        if (GestorOpciones.instancia != null)
                        {
                            GestorOpciones.instancia.musicaEncendida = musicaGuardada;
                            if (GestorOpciones.instancia.fuenteMusica != null)
                            {
                                if (musicaGuardada) GestorOpciones.instancia.fuenteMusica.Play();
                                else GestorOpciones.instancia.fuenteMusica.Pause();
                            }
                        }
                    }

                    if (GameManager.instancia != null)
                    {
                        if (datos.ContainsKey("oro")) GameManager.instancia.dineroActual = int.Parse(datos["oro"].ToString());

                        if (datos.ContainsKey("semillas"))
                        {
                            var semData = (Dictionary<string, object>)datos["semillas"];
                            GameManager.instancia.inventarioSemillas.Clear();
                            foreach (var item in semData) GameManager.instancia.inventarioSemillas[item.Key] = int.Parse(item.Value.ToString());
                        }

                        if (datos.ContainsKey("cosechas"))
                        {
                            GameManager.instancia.DeserializarInventarioCosechas((Dictionary<string, object>)datos["cosechas"]);
                        }
                        GameManager.instancia.SumarDinero(0);
                    }

                    if (datos.ContainsKey("parcelas"))
                    {
                        var dataParcelas = (Dictionary<string, object>)datos["parcelas"];
                        foreach (var p in FindObjectsOfType<Parcela>(true))
                            if (dataParcelas.ContainsKey(p.idUnico)) p.CargarEstado((Dictionary<string, object>)dataParcelas[p.idUnico]);
                    }

                    if (datos.ContainsKey("generadores"))
                    {
                        var dataGen = (Dictionary<string, object>)datos["generadores"];
                        foreach (var g in FindObjectsOfType<GeneradorManager>(true))
                            if (dataGen.ContainsKey(g.idUnico)) g.CargarEstado((Dictionary<string, object>)dataGen[g.idUnico]);
                    }

                    if (datos.ContainsKey("menas"))
                    {
                        var dataMena = (Dictionary<string, object>)datos["menas"];
                        foreach (var m in FindObjectsOfType<MenaMineral>(true))
                            if (dataMena.ContainsKey(m.idUnico)) m.CargarEstado((Dictionary<string, object>)dataMena[m.idUnico]);
                    }

                    if (datos.ContainsKey("gallineros"))
                    {
                        var dataGalli = (Dictionary<string, object>)datos["gallineros"];
                        foreach (var g in FindObjectsOfType<GallineroManager>(true))
                            if (dataGalli.ContainsKey(g.idUnico)) g.CargarEstado((Dictionary<string, object>)dataGalli[g.idUnico]);
                    }

                    if (datos.ContainsKey("desbloqueables"))
                    {
                        var dataDes = (Dictionary<string, object>)datos["desbloqueables"];
                        foreach (var d in FindObjectsOfType<Desbloqueable>(true))
                            if (dataDes.ContainsKey(d.idUnico)) d.CargarEstado((Dictionary<string, object>)dataDes[d.idUnico]);
                    }
                }
                else
                {
                    tutorialVisto = false;
                    if (GestorOpciones.instancia != null) GestorOpciones.instancia.MostrarBienvenida();
                    GuardarPartida();
                }
            }
            finally
            {
                // GARANTIZADO: La pantalla se quitará siempre
                if (GestorOpciones.instancia != null) GestorOpciones.instancia.OcultarPantallaCarga();
            }
        });
    }
}



