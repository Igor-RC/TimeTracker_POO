namespace TimeTracker;

// Modelo: um intervalo contínuo de uso de uma janela.
public record RegistroUso(string Aplicativo, string Titulo, DateTime Inicio, DateTime Fim)
{
    public TimeSpan Duracao => Fim - Inicio;
}
