using DesafioUbc.Api.Contratos;
using DesafioUbc.Api.Dados;
using Microsoft.EntityFrameworkCore;

namespace DesafioUbc.Api.Servicos;

public sealed class ServicoAutenticacao
{
    private readonly ContextoAplicacao _contextoAplicacao;
    private readonly ServicoTokenJwt _servicoTokenJwt;

    public ServicoAutenticacao(ContextoAplicacao contextoAplicacao, ServicoTokenJwt servicoTokenJwt)
    {
        _contextoAplicacao = contextoAplicacao;
        _servicoTokenJwt = servicoTokenJwt;
    }

    public async Task<RespostaLogin> AutenticarAsync(RequisicaoLogin requisicao, CancellationToken cancellationToken = default)
    {
        ValidarRequisicao(requisicao);

        var nomeUsuarioNormalizado = requisicao.NomeUsuario.Trim().ToLowerInvariant();
        var senhaNormalizada = requisicao.Senha.Trim();

        var usuario = await _contextoAplicacao.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(
                item => item.NomeUsuario.ToLower() == nomeUsuarioNormalizado,
                cancellationToken);

        if (usuario is null || usuario.Senha != senhaNormalizada)
        {
            throw new InvalidOperationException("Usuário ou senha inválidos.");
        }

        return _servicoTokenJwt.GerarToken(usuario);
    }

    private static void ValidarRequisicao(RequisicaoLogin requisicao)
    {
        if (string.IsNullOrWhiteSpace(requisicao.NomeUsuario))
        {
            throw new ArgumentException("O nome de usuário é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(requisicao.Senha))
        {
            throw new ArgumentException("A senha é obrigatória.");
        }
    }
}
