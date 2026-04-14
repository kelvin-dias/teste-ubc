using DesafioUbc.Api.Configuracoes;
using DesafioUbc.Api.Contratos;
using DesafioUbc.Api.Dados;
using DesafioUbc.Api.Servicos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

try
{
    await ExecutarVerificacoesAsync();
    Console.WriteLine("Testes automatizados concluídos com sucesso.");
    return 0;
}
catch (Exception excecao)
{
    Console.Error.WriteLine($"Falha nos testes automatizados: {excecao.Message}");
    Console.Error.WriteLine(excecao.ToString());
    return 1;
}

static async Task ExecutarVerificacoesAsync()
{
    var opcoesContexto = new DbContextOptionsBuilder<ContextoAplicacao>()
        .UseInMemoryDatabase($"DesafioUbcTestes-{Guid.NewGuid():N}")
        .Options;

    await using var contexto = new ContextoAplicacao(opcoesContexto);

    var servicoSementeDados = new ServicoSementeDados(contexto);
    await servicoSementeDados.SemearAsync();

    Assegurar(await contexto.Usuarios.CountAsync() == 1, "O usuário padrão não foi semeado.");
    Assegurar(await contexto.Estudantes.CountAsync() == 52, "A quantidade inicial de estudantes é inválida.");

    var opcoesJwt = Options.Create(new OpcoesJwt
    {
        Chave = "DESAFIO_UBC_CHAVE_JWT_TESTE_LOCAL_SUPER_SEGURA",
        Emissor = "DesafioUbc.Testes",
        Publico = "DesafioUbc.Testes",
        ExpiracaoEmMinutos = 30
    });

    var servicoTokenJwt = new ServicoTokenJwt(opcoesJwt);
    var servicoAutenticacao = new ServicoAutenticacao(contexto, servicoTokenJwt);
    var servicoEstudante = new ServicoEstudante(contexto);

    var respostaLogin = await servicoAutenticacao.AutenticarAsync(new RequisicaoLogin("admin", "123456"));
    Assegurar(!string.IsNullOrWhiteSpace(respostaLogin.Token), "O token JWT não foi gerado.");

    var estudantesIniciais = await servicoEstudante.ObterTodosAsync();
    Assegurar(estudantesIniciais.Count == 52, "A listagem inicial não retornou os estudantes esperados.");

    var estudanteCriado = await servicoEstudante.CriarAsync(new RequisicaoEstudante(
        "Teste Automatizado",
        12,
        7,
        8.4,
        "Rua de Teste, 123",
        "Pai de Teste",
        "Mae de Teste",
        new DateTime(2014, 4, 13)));

    Assegurar(estudanteCriado.Id > 0, "O estudante não foi criado.");

    var estudanteAtualizado = await servicoEstudante.AtualizarAsync(estudanteCriado.Id, new RequisicaoEstudante(
        "Teste Automatizado Atualizado",
        12,
        7,
        9.2,
        "Rua Atualizada, 456",
        "Pai Atualizado",
        "Mae Atualizada",
        new DateTime(2014, 4, 13)));

    Assegurar(estudanteAtualizado is not null, "O estudante não foi atualizado.");
    Assegurar(estudanteAtualizado!.Nome == "Teste Automatizado Atualizado", "O nome atualizado não foi persistido.");
    Assegurar(Math.Abs(estudanteAtualizado.NotaMedia - 9.2) < 0.001, "A nota atualizada não foi persistida.");

    var excluiu = await servicoEstudante.ExcluirAsync(estudanteCriado.Id);
    Assegurar(excluiu, "O estudante não foi excluído.");

    var estudantePosExclusao = await servicoEstudante.ObterPorIdAsync(estudanteCriado.Id);
    Assegurar(estudantePosExclusao is null, "O estudante ainda existe após a exclusão.");
}

static void Assegurar(bool condicao, string mensagem)
{
    if (!condicao)
    {
        throw new InvalidOperationException(mensagem);
    }
}
