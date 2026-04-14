namespace DesafioUbc.Api.Contratos;

public sealed record RequisicaoLogin(
    string NomeUsuario,
    string Senha);

public sealed record RequisicaoEstudante(
    string Nome,
    int Idade,
    int Serie,
    double NotaMedia,
    string Endereco,
    string NomePai,
    string NomeMae,
    DateTime DataNascimento);
