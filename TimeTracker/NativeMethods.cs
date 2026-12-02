using System.Runtime.InteropServices;
using System.Text;

namespace TimeTracker;

// reune as funcoes da DLL de sistema user32 usadas pelo programa
internal static class NativeMethods
{
    // retorna o identificador da janela em primeiro plano
    [DllImport("user32.dll")]
    internal static extern IntPtr GetForegroundWindow();

    // copia o titulo da janela
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    internal static extern int GetWindowText(IntPtr hWnd, StringBuilder texto, int tamanhoMaximo);

    // informa o id do processo
    [DllImport("user32.dll")]
    internal static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint idProcesso);
}
