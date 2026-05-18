using System.Collections.Generic;

[System.Serializable]
public class DatosUsuario
{
    public string nombre;
    public int dinero;
    public int nivel;
    public List<string> idSemillasDesbloqueadas;

    // Constructor vacío (obligatorio para Firebase)
    public DatosUsuario()
    {
        idSemillasDesbloqueadas = new List<string>();
    }

    // Constructor para cuando creamos una cuenta nueva
    public DatosUsuario(string nombreInicial)
    {
        nombre = nombreInicial;
        dinero = 100; // Dinero inicial para empezar la granja
        nivel = 1;

        // Todos empiezan con el trigo desbloqueado
        idSemillasDesbloqueadas = new List<string> { "trigo" };
    }
}