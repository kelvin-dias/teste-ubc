using Microsoft.AspNetCore.Mvc;

namespace DesafioUbc.Api.Controllers;

[ApiController]
[Route("/")]
public class StatusController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            nome = "Desafio UBC API",
            status = "online",
            autenticacao = "JWT",
            geradoEm = DateTimeOffset.UtcNow
        });
    }
}
