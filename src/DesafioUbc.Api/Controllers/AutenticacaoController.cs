using DesafioUbc.Api.Contratos;
using DesafioUbc.Api.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DesafioUbc.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AutenticacaoController : ControllerBase
{
    private readonly ServicoAutenticacao _servicoAutenticacao;

    public AutenticacaoController(ServicoAutenticacao servicoAutenticacao)
    {
        _servicoAutenticacao = servicoAutenticacao;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] RequisicaoLogin requisicao, CancellationToken cancellationToken)
    {
        try
        {
            var resposta = await _servicoAutenticacao.AutenticarAsync(requisicao, cancellationToken);
            return Ok(resposta);
        }
        catch (ArgumentException excecao)
        {
            return BadRequest(new { mensagem = excecao.Message });
        }
        catch (InvalidOperationException excecao)
        {
            return Unauthorized(new { mensagem = excecao.Message });
        }
    }
}
