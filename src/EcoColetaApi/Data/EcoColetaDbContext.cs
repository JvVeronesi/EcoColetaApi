using EcoColetaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoColetaApi.Data;

public class EcoColetaDbContext(DbContextOptions<EcoColetaDbContext> options) : DbContext(options)
{
    public DbSet<PontoColeta> PontosColeta => Set<PontoColeta>();
    public DbSet<TipoResiduo> TiposResiduo => Set<TipoResiduo>();
    public DbSet<Residuo> Residuos => Set<Residuo>();
    public DbSet<Alerta> Alertas => Set<Alerta>();
    public DbSet<Coleta> Coletas => Set<Coleta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PontoColeta>().ToTable("PontosColeta");
        modelBuilder.Entity<TipoResiduo>().ToTable("TiposResiduo");
        modelBuilder.Entity<Residuo>().ToTable("Residuos");
        modelBuilder.Entity<Alerta>().ToTable("Alertas");
        modelBuilder.Entity<Coleta>().ToTable("Coletas");

        modelBuilder.Entity<PontoColeta>().Property(x => x.CapacidadeMaximaKg).HasPrecision(18, 2);
        modelBuilder.Entity<PontoColeta>().Property(x => x.CapacidadeAtualKg).HasPrecision(18, 2);
        modelBuilder.Entity<PontoColeta>().Property(x => x.Ativo).HasConversion<int>().HasColumnType("NUMBER(1)");
        modelBuilder.Entity<TipoResiduo>().Property(x => x.Reciclavel).HasConversion<int>().HasColumnType("NUMBER(1)");
        modelBuilder.Entity<Residuo>().Property(x => x.QuantidadeKg).HasPrecision(18, 2);
    }
}
