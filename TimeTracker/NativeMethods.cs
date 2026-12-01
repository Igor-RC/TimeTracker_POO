using System.Runtime.InteropServices;
using System.Text;

namespace TimeTracker;

// Reúne as funções da DLL de sistema user32 usadas pelo programa.
internal static class NativeMethods
{
    // Retorna o identificador (handle) da janela em primeiro plano.
    [DllImport("user32.dll")]
    internal static extern IntPtr GetForegroundWindow();

    // Copia o título da janela para o StringBuilder.
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    internal static extern int GetWindowText(IntPtr hWnd, StringBuilder texto, int tamanhoMaximo);

    // Informa o ID do processo dono da janela.
    [DllImport("user32.dll")]
    internal static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint idProcesso);
}
