namespace DesafioUbc.Api.Configuracoes;

public sealed class OpcoesJwt
{
    public const string Secao = "Jwt";

    public string Chave { get; set; } = string.Empty;
    public string Emissor { get; set; } = string.Empty;
    public string Publico { get; set; } = string.Empty;
    public int ExpiracaoEmMinutos { get; set; } = 120;
}
