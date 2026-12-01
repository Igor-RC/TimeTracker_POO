using System.IO;
using System.Text;

namespace TimeTracker;

// grava os intervalos de uso em um arquivo .CSV
public class GravadorLog
{
    private readonly StringBuilder _pendente = new();

    public string Caminho { get; }

    // verdadeiro quando há linhas que ainda não foram para o arquivo
    public bool TemPendencias => _pendente.Length > 0;

    public GravadorLog()
    {
        string pasta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "TimeTracker");
        Directory.CreateDirectory(pasta);

        Caminho = Path.Combine(pasta, $"log_{DateTime.Now:yyyyMMdd_HHmmss_fff}.csv");
        File.WriteAllText(Caminho,
            "Inicio;Fim;Duracao;Aplicativo;Titulo" + Environment.NewLine, Encoding.UTF8);
    }

    public void Registrar(RegistroUso r)
    {
        _pendente.AppendLine(string.Join(";",
            r.Inicio.ToString("dd/MM/yyyy HH:mm:ss"),
            r.Fim.ToString("dd/MM/yyyy HH:mm:ss"),
            GeradorResumo.Formatar(r.Duracao),
            Proteger(r.Aplicativo),
            Proteger(r.Titulo)));

        Salvar();
    }

    // se o arquivo estiver bloqueado (aberto), tenta de novo depois
    public void Salvar()
    {
        if (!TemPendencias)
            return;

        try
        {
            File.AppendAllText(Caminho, _pendente.ToString(), Encoding.UTF8);
            _pendente.Clear();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // as linhas continuam guardadas em memória
        }
    }

    // coloca o texto entre aspas e impede que o Excel o trate como fórmula
    private static string Proteger(string texto)
    {
        if (texto.Length > 0 && "=+-@".Contains(texto[0]))
            texto = "'" + texto;

        return "\"" + texto.Replace("\"", "\"\"") + "\"";
    }
}
