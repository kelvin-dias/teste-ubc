using System.Text;
using DesafioUbc.Api.Configuracoes;
using DesafioUbc.Api.Dados;
using DesafioUbc.Api.Servicos;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace DesafioUbc.Api.Extensoes;

public static class ExtensoesServico
{
    public static IServiceCollection AdicionarServicosAplicacao(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<OpcoesJwt>(configuration.GetSection(OpcoesJwt.Secao));
        services.Configure<OpcoesBancoEmMemoria>(configuration.GetSection(OpcoesBancoEmMemoria.Secao));

        var opcoesBancoEmMemoria = configuration.GetSection(OpcoesBancoEmMemoria.Secao).Get<OpcoesBancoEmMemoria>() ?? new OpcoesBancoEmMemoria();
        var opcoesJwt = configuration.GetSection(OpcoesJwt.Secao).Get<OpcoesJwt>() ?? new OpcoesJwt();

        services.AddDbContext<ContextoAplicacao>(options =>
        {
            options.UseInMemoryDatabase(opcoesBancoEmMemoria.Nome);
        });

        services.AddCors(opcoes =>
        {
            opcoes.AddDefaultPolicy(policy => policy
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowAnyOrigin());
        });

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opcoes =>
            {
                opcoes.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = opcoesJwt.Emissor,
                    ValidAudience = opcoesJwt.Publico,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(opcoesJwt.Chave)),
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization();
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(opcoes =>
        {
            opcoes.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Desafio UBC API",
                Version = "v1",
                Description = "API .NET 8 com CRUD de estudantes e autenticação JWT."
            });

            opcoes.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Informe o token JWT no formato: Bearer {token}"
            });

            opcoes.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        services.AddScoped<ServicoTokenJwt>();
        services.AddScoped<ServicoAutenticacao>();
        services.AddScoped<ServicoEstudante>();
        services.AddScoped<ServicoSementeDados>();

        return services;
    }
}
