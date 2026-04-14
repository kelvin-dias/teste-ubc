using DesafioUbc.Api.Entidades;
using Microsoft.EntityFrameworkCore;

namespace DesafioUbc.Api.Dados;

public sealed class ContextoAplicacao : DbContext
{
    public ContextoAplicacao(DbContextOptions<ContextoAplicacao> options)
        : base(options)
    {
    }

    public DbSet<Estudante> Estudantes => Set<Estudante>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
}
