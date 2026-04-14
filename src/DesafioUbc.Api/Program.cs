using DesafioUbc.Api.Extensoes;
using DesafioUbc.Api.Servicos;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AdicionarServicosAplicacao(builder.Configuration);
builder.Services.AddControllers();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

using (var escopo = app.Services.CreateScope())
{
    var servicoSementeDados = escopo.ServiceProvider.GetRequiredService<ServicoSementeDados>();
    await servicoSementeDados.SemearAsync();
}

app.MapControllers();

app.Run();

public partial class Program;
