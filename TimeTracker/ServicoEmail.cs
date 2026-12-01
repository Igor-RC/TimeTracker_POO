using System.Net;
using System.Net.Mail;
using System.Text;

namespace TimeTracker;

// Envia o relatório por SMTP somente para o próprio usuário.
public class ServicoEmail
{
    private readonly ConfiguracaoEmail _config;

    public ServicoEmail(ConfiguracaoEmail config)
    {
        _config = config;
    }

    public async Task EnviarAsync(string corpo, string? caminhoAnexo = null)
    {
        // Remetente e destinatário são o mesmo endereço.
        using var mensagem = new MailMessage(_config.Endereco, _config.Endereco)
        {
            Subject = $"Relatório de uso - {DateTime.Now:dd/MM/yyyy HH:mm}",
            SubjectEncoding = Encoding.UTF8,
            Body = corpo,
            BodyEncoding = Encoding.UTF8
        };

        if (caminhoAnexo is not null)
            mensagem.Attachments.Add(new Attachment(caminhoAnexo));

        using var cliente = new SmtpClient(_config.Servidor, _config.Porta)
        {
            EnableSsl = true, // conexão criptografada (STARTTLS na porta 587)
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(_config.Endereco, _config.Senha)
        };

        // Cancela o envio se o servidor não responder em 30 segundos.
        using var limite = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await cliente.SendMailAsync(mensagem, limite.Token);
    }
}
