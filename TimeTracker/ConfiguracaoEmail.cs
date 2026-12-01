namespace TimeTracker;

// Dados informados pelo usuário. A senha não é gravada em disco.
public record ConfiguracaoEmail(string Servidor, int Porta, string Endereco, string Senha);
