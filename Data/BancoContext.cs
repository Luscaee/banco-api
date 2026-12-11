using Microsoft.EntityFrameworkCore;

namespace banco_api.Data;

public class BancoContext : DbContext
{
    public BancoContext(DbContextOptions<BancoContext> options) : base(options)
    {
    }

    public DbSet<Agencia> Agencias { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Agencia>(entity =>
        {
            entity.HasIndex(a => new { a.Nome, a.Cidade }).IsUnique();
            entity.Property(a => a.Nome).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Cidade).IsRequired().HasMaxLength(14);
        });
    }
}