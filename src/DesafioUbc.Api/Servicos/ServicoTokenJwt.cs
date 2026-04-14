using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DesafioUbc.Api.Configuracoes;
using DesafioUbc.Api.Contratos;
using DesafioUbc.Api.Entidades;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace DesafioUbc.Api.Servicos;

public sealed class ServicoTokenJwt
{
    private readonly OpcoesJwt _opcoesJwt;

    public ServicoTokenJwt(IOptions<OpcoesJwt> opcoesJwt)
    {
        _opcoesJwt = opcoesJwt.Value;
    }

    public RespostaLogin GerarToken(Usuario usuario)
    {
        var agora = DateTimeOffset.UtcNow;
        var expiraEm = agora.AddMinutes(_opcoesJwt.ExpiracaoEmMinutos);
        var chaveSeguranca = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opcoesJwt.Chave));
        var credenciais = new SigningCredentials(chaveSeguranca, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, usuario.NomeUsuario),
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.NomeUsuario)
        };

        var token = new JwtSecurityToken(
            issuer: _opcoesJwt.Emissor,
            audience: _opcoesJwt.Publico,
            claims: claims,
            notBefore: agora.UtcDateTime,
            expires: expiraEm.UtcDateTime,
            signingCredentials: credenciais);

        var tokenSerializado = new JwtSecurityTokenHandler().WriteToken(token);
        return new RespostaLogin(tokenSerializado, expiraEm, usuario.NomeUsuario);
    }
}
