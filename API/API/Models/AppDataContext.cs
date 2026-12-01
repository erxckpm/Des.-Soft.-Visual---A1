
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class AppDataContext : DbContext
{
    public DbSet<Chamado> Chamados { get; set; }

    public AppDataContext(DbContextOptions<AppDataContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=Erick.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Chamado>().HasData(
            new Chamado
            {
                Id = 1,
                Descricao = "Formatar computador",
                CriadoEm = new DateTime(2026, 11, 30, 10, 0, 0),
                Status = "Aberto"
            },
            new Chamado
            {
                Id = 2,
                Descricao = "Trocar tinta da impressora",
                CriadoEm = new DateTime(2026, 11, 30, 11, 0, 0),
                Status = "Aberto"
            },
            new Chamado
            {
                Id = 3,
                Descricao = "Trocar teclado",
                CriadoEm = new DateTime(2026, 11, 30, 12, 0, 0),
                Status = "Aberto"
            }
        );
    }
}
