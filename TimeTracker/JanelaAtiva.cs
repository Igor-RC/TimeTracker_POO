namespace TimeTracker;

// Modelo: janela em uso em um instante.
// Por ser um record, duas janelas com os mesmos dados são consideradas iguais.
public record JanelaAtiva(string Aplicativo, string Titulo);
