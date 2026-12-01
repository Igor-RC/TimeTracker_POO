using System.Net.Mail;

namespace TimeTracker;

// Interface gráfica: recebe as ações do usuário e usa as demais classes.
public class FormPrincipal : Form
{
    private readonly MonitorJanela _monitor = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };
    private RastreadorTempo _rastreador = new();
    private GravadorLog? _log;
    private bool _enviando;

    private readonly Button _botaoIniciar = new() { Text = "Iniciar", AutoSize = true };
    private readonly Button _botaoParar = new() { Text = "Parar", AutoSize = true, Enabled = false };
    private readonly Label _status = new()
    {
        Text = "Clique em Iniciar para monitorar o seu uso.",
        AutoSize = true,
        UseMnemonic = false,
        Margin = new Padding(3, 8, 3, 8)
    };
    private readonly DataGridView _tabela = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        RowHeadersVisible = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    private readonly TextBox _email = new() { Width = 300 };
    private readonly TextBox _senha = new() { Width = 300, UseSystemPasswordChar = true };
    private readonly TextBox _servidor = new() { Width = 300, Text = "smtp.gmail.com" };
    private readonly NumericUpDown _porta = new() { Minimum = 1, Maximum = 65535, Value = 587 };
    private readonly CheckBox _anexar = new() { Text = "Anexar o log detalhado (CSV)", AutoSize = true };
    private readonly Button _botaoEnviar = new() { Text = "Enviar relatório", AutoSize = true, Enabled = false };

    public FormPrincipal()
    {
        SuspendLayout();
        Text = "Time Tracker";
        Font = new Font("Segoe UI", 9F);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(700, 560);
        MinimumSize = new Size(600, 500);
        StartPosition = FormStartPosition.CenterScreen;

        MontarTela();
        ResumeLayout(true);

        _botaoIniciar.Click += (sender, e) => Iniciar();
        _botaoParar.Click += (sender, e) => Parar(mostrarResumo: true);
        _botaoEnviar.Click += EnviarRelatorio;
        _timer.Tick += (sender, e) => Ler();
        FormClosing += AoFechar;
        FormClosed += (sender, e) => _timer.Dispose();
    }

    private void MontarTela()
    {
        var botoes = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        botoes.Controls.AddRange(new Control[] { _botaoIniciar, _botaoParar });

        _tabela.Columns.Add("Aplicativo", "Aplicativo");
        _tabela.Columns.Add("Tempo", "Tempo");
        _tabela.Columns.Add("Percentual", "Percentual");

        var campos = new TableLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, ColumnCount = 2 };
        AdicionarCampo(campos, "Seu e-mail:", _email);
        AdicionarCampo(campos, "Senha de app:", _senha);
        AdicionarCampo(campos, "Servidor SMTP:", _servidor);
        AdicionarCampo(campos, "Porta:", _porta);
        AdicionarCampo(campos, "", _anexar);
        AdicionarCampo(campos, "", _botaoEnviar);

        var grupo = new GroupBox
        {
            Text = "Enviar relatório para o meu e-mail",
            AutoSize = true,
            Dock = DockStyle.Fill
        };
        grupo.Controls.Add(campos);

        var principal = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(8)
        };
        principal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        principal.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        principal.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        principal.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        principal.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        principal.Controls.Add(botoes, 0, 0);
        principal.Controls.Add(_status, 0, 1);
        principal.Controls.Add(_tabela, 0, 2);
        principal.Controls.Add(grupo, 0, 3);

        Controls.Add(principal);
    }

    private static void AdicionarCampo(TableLayoutPanel painel, string rotulo, Control campo)
    {
        int linha = painel.RowCount++;
        painel.Controls.Add(new Label { Text = rotulo, AutoSize = true, Anchor = AnchorStyles.Left }, 0, linha);
        painel.Controls.Add(campo, 1, linha);
    }

    private void Iniciar()
    {
        try
        {
            _log = new GravadorLog();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Avisar($"Não foi possível criar o log:\n{ex.Message}");
            return;
        }

        _rastreador = new RastreadorTempo();
        _tabela.RowCount = 0;
        AtualizarBotoes(monitorando: true);

        Ler(); // primeira leitura imediata
        _timer.Start();
    }

    // Executado a cada segundo.
    private void Ler()
    {
        JanelaAtiva? janela = _monitor.ObterJanelaAtiva();
        RegistroUso? encerrado = _rastreador.Atualizar(janela, DateTime.Now);

        if (encerrado is not null)
            _log?.Registrar(encerrado);

        _status.Text = janela is null
            ? "Nenhuma janela ativa"
            : $"Em uso: {janela.Aplicativo} - {Encurtar(janela.Titulo)}";

        AtualizarTabela();
    }

    private void Parar(bool mostrarResumo)
    {
        _timer.Stop();

        RegistroUso? ultimo = _rastreador.Finalizar(DateTime.Now);
        if (ultimo is not null)
            _log?.Registrar(ultimo);
        _log?.Salvar();

        AtualizarTabela();
        AtualizarBotoes(monitorando: false);
        _status.Text = $"Monitoramento encerrado. Log: {_log?.Caminho}";

        if (!mostrarResumo)
            return;

        if (_log?.TemPendencias == true)
            Avisar("O log está bloqueado. Feche o arquivo no Excel; o programa tentará salvar novamente ao enviar ou fechar.");

        MessageBox.Show(this, GeradorResumo.MontarTexto(_rastreador.Registros), "Resumo de uso");
    }

    private void AtualizarTabela()
    {
        List<ResumoAplicativo> resumo = GeradorResumo.Gerar(_rastreador.RegistrosComAtual());

        _tabela.RowCount = resumo.Count;
        for (int i = 0; i < resumo.Count; i++)
        {
            _tabela.Rows[i].SetValues(
                resumo[i].Aplicativo,
                GeradorResumo.Formatar(resumo[i].Tempo),
                $"{resumo[i].Percentual:F1}%");
        }
    }

    private void AtualizarBotoes(bool monitorando)
    {
        _botaoIniciar.Enabled = !monitorando && !_enviando;
        _botaoParar.Enabled = monitorando;
        _botaoEnviar.Enabled = !monitorando && !_enviando && _rastreador.Registros.Count > 0;
    }

    private async void EnviarRelatorio(object? sender, EventArgs e)
    {
        string endereco = _email.Text.Trim();
        string servidor = _servidor.Text.Trim();
        string senha = _senha.Text;

        if (!MailAddress.TryCreate(endereco, out _) || servidor.Length == 0 || senha.Length == 0)
        {
            Avisar("Preencha um e-mail válido, a senha de app e o servidor SMTP.");
            return;
        }

        // O Google exibe a senha de app em blocos separados por espaços.
        if (servidor.Equals("smtp.gmail.com", StringComparison.OrdinalIgnoreCase))
            senha = senha.Replace(" ", "");

        string? anexo = null;
        if (_anexar.Checked)
        {
            _log?.Salvar();
            if (_log is null || _log.TemPendencias)
            {
                Avisar("Feche o arquivo de log no Excel e tente novamente.");
                return;
            }
            anexo = _log.Caminho;
        }

        var servico = new ServicoEmail(
            new ConfiguracaoEmail(servidor, (int)_porta.Value, endereco, senha));

        _enviando = true;
        AtualizarBotoes(monitorando: false);
        _status.Text = "Enviando e-mail...";

        try
        {
            await servico.EnviarAsync(GeradorResumo.MontarTexto(_rastreador.Registros), anexo);
            _status.Text = "Relatório enviado.";
            MessageBox.Show(this, "Relatório enviado para o seu e-mail.", "Time Tracker");
        }
        catch (OperationCanceledException)
        {
            _status.Text = "Falha no envio.";
            Avisar("O servidor não respondeu a tempo. Verifique a internet e a porta.");
        }
        catch (Exception ex)
        {
            _status.Text = "Falha no envio.";
            Avisar($"Erro ao enviar:\n{ex.Message}\n{ex.InnerException?.Message}");
        }
        finally
        {
            _enviando = false;
            AtualizarBotoes(monitorando: false);
        }
    }

    private void AoFechar(object? sender, FormClosingEventArgs e)
    {
        // Ao fechar durante o monitoramento, encerra e mostra o resumo.
        if (_timer.Enabled)
            Parar(mostrarResumo: e.CloseReason != CloseReason.WindowsShutDown);
        else
            _log?.Salvar();
    }

    private void Avisar(string mensagem) =>
        MessageBox.Show(this, mensagem, "Time Tracker", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private static string Encurtar(string texto) =>
        texto.Length <= 60 ? texto : texto[..60] + "...";
}
