namespace TimeTracker;

// dados informados pelo usuario. a senha nao e gravada em disco
public record ConfiguracaoEmail(string Servidor, int Porta, string Endereco, string Senha);
