namespace DesafioUbc.Api.Contratos;

public sealed record RespostaLogin(
    string Token,
    DateTimeOffset ExpiraEm,
    string NomeUsuario);

public sealed record RespostaEstudante(
    int Id,
    string Nome,
    int Idade,
    int Serie,
    double NotaMedia,
    string Endereco,
    string NomePai,
    string NomeMae,
    DateTime DataNascimento);
