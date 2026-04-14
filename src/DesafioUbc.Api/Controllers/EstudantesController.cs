using DesafioUbc.Api.Contratos;
using DesafioUbc.Api.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DesafioUbc.Api.Controllers;

[ApiController]
[Route("api/students")]
[Authorize]
public class EstudantesController : ControllerBase
{
    private readonly ServicoEstudante _servicoEstudante;

    public EstudantesController(ServicoEstudante servicoEstudante)
    {
        _servicoEstudante = servicoEstudante;
    }

    [HttpGet]
    public async Task<IActionResult> ObterTodos(CancellationToken cancellationToken)
    {
        var resposta = await _servicoEstudante.ObterTodosAsync(cancellationToken);
        return Ok(resposta);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id, CancellationToken cancellationToken)
    {
        var resposta = await _servicoEstudante.ObterPorIdAsync(id, cancellationToken);
        return resposta is null
            ? NotFound(new { mensagem = "Estudante não encontrado." })
            : Ok(resposta);
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] RequisicaoEstudante requisicao, CancellationToken cancellationToken)
    {
        try
        {
            var resposta = await _servicoEstudante.CriarAsync(requisicao, cancellationToken);
            return CreatedAtAction(nameof(ObterPorId), new { id = resposta.Id }, resposta);
        }
        catch (ArgumentException excecao)
        {
            return BadRequest(new { mensagem = excecao.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] RequisicaoEstudante requisicao, CancellationToken cancellationToken)
    {
        try
        {
            var resposta = await _servicoEstudante.AtualizarAsync(id, requisicao, cancellationToken);
            return resposta is null
                ? NotFound(new { mensagem = "Estudante não encontrado." })
                : Ok(resposta);
        }
        catch (ArgumentException excecao)
        {
            return BadRequest(new { mensagem = excecao.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id, CancellationToken cancellationToken)
    {
        var excluiu = await _servicoEstudante.ExcluirAsync(id, cancellationToken);
        return excluiu
            ? NoContent()
            : NotFound(new { mensagem = "Estudante não encontrado." });
    }
}
