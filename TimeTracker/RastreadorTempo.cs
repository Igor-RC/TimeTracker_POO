namespace TimeTracker;

// Transforma as leituras feitas a cada segundo em intervalos de uso.
public class RastreadorTempo
{
    // Um intervalo maior que este entre leituras indica que o computador
    // ficou suspenso; esse período não é contado.
    private static readonly TimeSpan PausaMaxima = TimeSpan.FromSeconds(5);

    private readonly List<RegistroUso> _registros = new();
    private JanelaAtiva? _janelaAtual;
    private DateTime _inicio;
    private DateTime _ultimaLeitura;

    // Somente leitura para as outras classes (encapsulamento).
    public IReadOnlyList<RegistroUso> Registros => _registros;

    // Recebe a leitura atual e devolve o intervalo encerrado, se houver.
    public RegistroUso? Atualizar(JanelaAtiva? janela, DateTime agora)
    {
        RegistroUso? encerrado = null;

        if (agora - _ultimaLeitura > PausaMaxima)
            encerrado = Encerrar(_ultimaLeitura);
        else if (janela != _janelaAtual)
            encerrado = Encerrar(agora);

        if (_janelaAtual is null && janela is not null)
        {
            _janelaAtual = janela;
            _inicio = agora;
        }

        _ultimaLeitura = agora;
        return encerrado;
    }

    // Fecha o último intervalo quando o monitoramento termina.
    public RegistroUso? Finalizar(DateTime agora)
    {
        bool houvePausa = agora - _ultimaLeitura > PausaMaxima;
        return Encerrar(houvePausa ? _ultimaLeitura : agora);
    }

    // Intervalos já encerrados mais o que ainda está em andamento.
    public IEnumerable<RegistroUso> RegistrosComAtual()
    {
        if (_janelaAtual is null)
            return _registros;

        return _registros.Append(CriarRegistro(_janelaAtual, _ultimaLeitura));
    }

    private RegistroUso? Encerrar(DateTime fim)
    {
        if (_janelaAtual is null)
            return null;

        RegistroUso registro = CriarRegistro(_janelaAtual, fim);
        _janelaAtual = null;

        if (registro.Duracao <= TimeSpan.Zero)
            return null;

        _registros.Add(registro);
        return registro;
    }

    private RegistroUso CriarRegistro(JanelaAtiva janela, DateTime fim) =>
        new(janela.Aplicativo, janela.Titulo, _inicio, fim);
}
