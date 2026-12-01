using System.Diagnostics;
using System.Text;

namespace TimeTracker;

// Serviço: esconde os detalhes da API do Windows (encapsulamento).
public class MonitorJanela
{
    // Retorna null quando não há janela ativa identificável.
    public JanelaAtiva? ObterJanelaAtiva()
    {
        IntPtr handle = NativeMethods.GetForegroundWindow();
        if (handle == IntPtr.Zero)
            return null;

        var titulo = new StringBuilder(512);
        NativeMethods.GetWindowText(handle, titulo, titulo.Capacity);

        NativeMethods.GetWindowThreadProcessId(handle, out uint idProcesso);
        if (idProcesso == 0)
            return null;

        return new JanelaAtiva(ObterNomeProcesso((int)idProcesso), titulo.ToString());
    }

    private static string ObterNomeProcesso(int id)
    {
        try
        {
            using Process processo = Process.GetProcessById(id);
            return processo.ProcessName;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            // O processo pode ter sido encerrado entre as duas chamadas.
            return "Desconhecido";
        }
    }
}
