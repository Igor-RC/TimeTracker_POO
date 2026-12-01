namespace TimeTracker;

public partial class Form1 : Form
{
    private readonly MonitorJanela _monitor = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };
    private readonly Label _rotulo = new()
    {
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleCenter,
        UseMnemonic = false // exibe o caractere & normalmente
    };

    public Form1()
    {
        InitializeComponent();

        Text = "Time Tracker - Etapa 1";
        ClientSize = new Size(600, 150);
        Controls.Add(_rotulo);

        // A cada segundo, consulta qual janela está em uso.
        _timer.Tick += AtualizarTela;
        _timer.Start();

        FormClosed += (sender, e) => _timer.Dispose();
    }

    private void AtualizarTela(object? sender, EventArgs e)
    {
        JanelaAtiva? janela = _monitor.ObterJanelaAtiva();

        _rotulo.Text = janela is null
            ? "Nenhuma janela ativa"
            : $"Aplicativo: {janela.Aplicativo}\nTítulo: {janela.Titulo}";
    }
}
