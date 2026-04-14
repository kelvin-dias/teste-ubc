using DesafioUbc.Api.Contratos;
using DesafioUbc.Api.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace DesafioUbc.Api.Extensoes;

public static class ExtensoesRotas
{
    public static IEndpointRouteBuilder MapearRotasAplicacao(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", () => Results.Ok(new
        {
            nome = "Desafio UBC API",
            status = "online",
            autenticacao = "JWT",
            geradoEm = DateTimeOffset.UtcNow
        }));

        app.MapearRotasAutenticacao();
        app.MapearRotasEstudantes();
        return app;
    }

    public static IEndpointRouteBuilder MapearRotasAutenticacao(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/auth").WithTags("Autenticação");

        grupo.MapPost("/login", async (
            [FromBody] RequisicaoLogin requisicao,
            ServicoAutenticacao servicoAutenticacao,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var resposta = await servicoAutenticacao.AutenticarAsync(requisicao, cancellationToken);
                return Results.Ok(resposta);
            }
            catch (ArgumentException excecao)
            {
                return Results.BadRequest(new { mensagem = excecao.Message });
            }
            catch (InvalidOperationException excecao)
            {
                return Results.Json(new { mensagem = excecao.Message }, statusCode: StatusCodes.Status401Unauthorized);
            }
        })
        .WithName("RealizarLogin")
        .Produces<RespostaLogin>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized);

        return app;
    }

    public static IEndpointRouteBuilder MapearRotasEstudantes(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/students")
            .WithTags("Estudantes")
            .RequireAuthorization();

        grupo.MapGet("/", async (
            ServicoEstudante servicoEstudante,
            CancellationToken cancellationToken) =>
        {
            var resposta = await servicoEstudante.ObterTodosAsync(cancellationToken);
            return Results.Ok(resposta);
        })
        .WithName("ObterEstudantes")
        .Produces<IReadOnlyList<RespostaEstudante>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized);

        grupo.MapGet("/{id:int}", async (
            int id,
            ServicoEstudante servicoEstudante,
            CancellationToken cancellationToken) =>
        {
            var resposta = await servicoEstudante.ObterPorIdAsync(id, cancellationToken);
            return resposta is null
                ? Results.NotFound(new { mensagem = "Estudante não encontrado." })
                : Results.Ok(resposta);
        })
        .WithName("ObterEstudantePorId")
        .Produces<RespostaEstudante>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status404NotFound);

        grupo.MapPost("/", async (
            [FromBody] RequisicaoEstudante requisicao,
            ServicoEstudante servicoEstudante,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var resposta = await servicoEstudante.CriarAsync(requisicao, cancellationToken);
                return Results.Created($"/api/students/{resposta.Id}", resposta);
            }
            catch (ArgumentException excecao)
            {
                return Results.BadRequest(new { mensagem = excecao.Message });
            }
        })
        .WithName("CriarEstudante")
        .Produces<RespostaEstudante>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized);

        grupo.MapPut("/{id:int}", async (
            int id,
            [FromBody] RequisicaoEstudante requisicao,
            ServicoEstudante servicoEstudante,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var resposta = await servicoEstudante.AtualizarAsync(id, requisicao, cancellationToken);
                return resposta is null
                    ? Results.NotFound(new { mensagem = "Estudante não encontrado." })
                    : Results.Ok(resposta);
            }
            catch (ArgumentException excecao)
            {
                return Results.BadRequest(new { mensagem = excecao.Message });
            }
        })
        .WithName("AtualizarEstudante")
        .Produces<RespostaEstudante>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status404NotFound);

        grupo.MapDelete("/{id:int}", async (
            int id,
            ServicoEstudante servicoEstudante,
            CancellationToken cancellationToken) =>
        {
            var excluiu = await servicoEstudante.ExcluirAsync(id, cancellationToken);
            return excluiu
                ? Results.NoContent()
                : Results.NotFound(new { mensagem = "Estudante não encontrado." });
        })
        .WithName("ExcluirEstudante")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status404NotFound);

        return app;
    }
}
