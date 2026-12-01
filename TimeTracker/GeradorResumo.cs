using System.Text;

namespace TimeTracker;

// Soma os intervalos por aplicativo e monta o texto do relatório.
public static class GeradorResumo
{
    public static List<ResumoAplicativo> Gerar(IEnumerable<RegistroUso> registros)
    {
        var grupos = registros
            .GroupBy(r => r.Aplicativo)
            .Select(g => new { Nome = g.Key, Ticks = g.Sum(r => r.Duracao.Ticks) })
            .OrderByDescending(g => g.Ticks)
            .ToList();

        long total = grupos.Sum(g => g.Ticks);

        return grupos
            .Select(g => new ResumoAplicativo(
                g.Nome,
                TimeSpan.FromTicks(g.Ticks),
                total == 0 ? 0 : 100.0 * g.Ticks / total))
            .ToList();
    }

    public static string MontarTexto(IEnumerable<RegistroUso> registros)
    {
        var lista = registros.ToList();
        if (lista.Count == 0)
            return "Nenhum uso foi registrado.";

        List<ResumoAplicativo> resumo = Gerar(lista);
        var total = TimeSpan.FromTicks(resumo.Sum(r => r.Tempo.Ticks));

        var texto = new StringBuilder();
        texto.AppendLine("Relatório de uso - Time Tracker");
        texto.AppendLine($"Início: {lista.Min(r => r.Inicio):dd/MM/yyyy HH:mm:ss}");
        texto.AppendLine($"Fim: {lista.Max(r => r.Fim):dd/MM/yyyy HH:mm:ss}");
        texto.AppendLine($"Tempo total: {Formatar(total)}");
        texto.AppendLine();

        foreach (ResumoAplicativo r in resumo)
            texto.AppendLine($"{r.Aplicativo}: {Formatar(r.Tempo)} ({r.Percentual:F1}%)");

        return texto.ToString();
    }

    public static string Formatar(TimeSpan t) =>
        $"{(int)t.TotalHours:00}:{t.Minutes:00}:{t.Seconds:00}";
}
