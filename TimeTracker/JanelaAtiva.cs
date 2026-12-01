namespace TimeTracker;

// Modelo: representa a janela em uso em um instante.
public class JanelaAtiva
{
    public string Aplicativo { get; }
    public string Titulo { get; }

    public JanelaAtiva(string aplicativo, string titulo)
    {
        Aplicativo = aplicativo;
        Titulo = titulo;
    }
}
