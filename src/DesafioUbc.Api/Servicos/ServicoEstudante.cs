using DesafioUbc.Api.Contratos;
using DesafioUbc.Api.Dados;
using DesafioUbc.Api.Mapeamentos;
using Microsoft.EntityFrameworkCore;

namespace DesafioUbc.Api.Servicos;

public sealed class ServicoEstudante
{
    private readonly ContextoAplicacao _contextoAplicacao;

    public ServicoEstudante(ContextoAplicacao contextoAplicacao)
    {
        _contextoAplicacao = contextoAplicacao;
    }

    public async Task<IReadOnlyList<RespostaEstudante>> ObterTodosAsync(CancellationToken cancellationToken = default)
    {
        var estudantes = await _contextoAplicacao.Estudantes
            .AsNoTracking()
            .OrderBy(item => item.Nome)
            .ToListAsync(cancellationToken);

        return estudantes.Select(item => item.ParaResposta()).ToList();
    }

    public async Task<RespostaEstudante?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var estudante = await _contextoAplicacao.Estudantes
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        return estudante?.ParaResposta();
    }

    public async Task<RespostaEstudante> CriarAsync(RequisicaoEstudante requisicao, CancellationToken cancellationToken = default)
    {
        ValidarRequisicao(requisicao);

        var estudante = requisicao.ParaEntidade();
        _contextoAplicacao.Estudantes.Add(estudante);
        await _contextoAplicacao.SaveChangesAsync(cancellationToken);

        return estudante.ParaResposta();
    }

    public async Task<RespostaEstudante?> AtualizarAsync(int id, RequisicaoEstudante requisicao, CancellationToken cancellationToken = default)
    {
        ValidarRequisicao(requisicao);

        var estudante = await _contextoAplicacao.Estudantes.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (estudante is null)
        {
            return null;
        }

        estudante.AtualizarCom(requisicao);
        await _contextoAplicacao.SaveChangesAsync(cancellationToken);

        return estudante.ParaResposta();
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken = default)
    {
        var estudante = await _contextoAplicacao.Estudantes.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (estudante is null)
        {
            return false;
        }

        _contextoAplicacao.Estudantes.Remove(estudante);
        await _contextoAplicacao.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static void ValidarRequisicao(RequisicaoEstudante requisicao)
    {
        if (string.IsNullOrWhiteSpace(requisicao.Nome))
        {
            throw new ArgumentException("O nome do estudante é obrigatório.");
        }

        if (requisicao.Idade <= 0 || requisicao.Idade > 120)
        {
            throw new ArgumentException("A idade informada é inválida.");
        }

        if (requisicao.Serie <= 0 || requisicao.Serie > 12)
        {
            throw new ArgumentException("A série informada é inválida.");
        }

        if (requisicao.NotaMedia < 0 || requisicao.NotaMedia > 10)
        {
            throw new ArgumentException("A nota média deve estar entre 0 e 10.");
        }

        if (string.IsNullOrWhiteSpace(requisicao.Endereco))
        {
            throw new ArgumentException("O endereço é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(requisicao.NomePai))
        {
            throw new ArgumentException("O nome do pai é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(requisicao.NomeMae))
        {
            throw new ArgumentException("O nome da mãe é obrigatório.");
        }

        if (requisicao.DataNascimento == default || requisicao.DataNascimento.Date > DateTime.UtcNow.Date)
        {
            throw new ArgumentException("A data de nascimento informada é inválida.");
        }
    }
}
