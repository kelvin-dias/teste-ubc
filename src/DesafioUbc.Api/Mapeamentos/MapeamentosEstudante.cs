using DesafioUbc.Api.Contratos;
using DesafioUbc.Api.Entidades;

namespace DesafioUbc.Api.Mapeamentos;

public static class MapeamentosEstudante
{
    public static RespostaEstudante ParaResposta(this Estudante estudante) =>
        new(
            estudante.Id,
            estudante.Nome,
            estudante.Idade,
            estudante.Serie,
            estudante.NotaMedia,
            estudante.Endereco,
            estudante.NomePai,
            estudante.NomeMae,
            estudante.DataNascimento);

    public static Estudante ParaEntidade(this RequisicaoEstudante requisicao) =>
        new()
        {
            Nome = requisicao.Nome.Trim(),
            Idade = requisicao.Idade,
            Serie = requisicao.Serie,
            NotaMedia = requisicao.NotaMedia,
            Endereco = requisicao.Endereco.Trim(),
            NomePai = requisicao.NomePai.Trim(),
            NomeMae = requisicao.NomeMae.Trim(),
            DataNascimento = requisicao.DataNascimento.Date
        };

    public static void AtualizarCom(this Estudante estudante, RequisicaoEstudante requisicao)
    {
        estudante.Nome = requisicao.Nome.Trim();
        estudante.Idade = requisicao.Idade;
        estudante.Serie = requisicao.Serie;
        estudante.NotaMedia = requisicao.NotaMedia;
        estudante.Endereco = requisicao.Endereco.Trim();
        estudante.NomePai = requisicao.NomePai.Trim();
        estudante.NomeMae = requisicao.NomeMae.Trim();
        estudante.DataNascimento = requisicao.DataNascimento.Date;
    }
}
