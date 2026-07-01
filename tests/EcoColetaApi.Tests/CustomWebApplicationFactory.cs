using EcoColetaApi.Data;
using EcoColetaApi.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace EcoColetaApi.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly InMemoryDatabaseRoot _databaseRoot = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<EcoColetaDbContext>));
            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<EcoColetaDbContext>(options =>
                options.UseInMemoryDatabase("EcoColetaTests", _databaseRoot));

            using var scope = services.BuildServiceProvider().CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<EcoColetaDbContext>();
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
            SeedTestData(context);
        });
    }

    private static void SeedTestData(EcoColetaDbContext context)
    {
        if (context.PontosColeta.Any() || context.TiposResiduo.Any())
        {
            return;
        }

        context.PontosColeta.AddRange(
            new PontoColeta { Id = 1, Nome = "Ecoponto Centro", Localizacao = "Rua das Flores, 100 - Centro", CapacidadeMaximaKg = 500, CapacidadeAtualKg = 120, Ativo = true },
            new PontoColeta { Id = 2, Nome = "Estacao Verde Zona Norte", Localizacao = "Av. Sustentavel, 850 - Zona Norte", CapacidadeMaximaKg = 800, CapacidadeAtualKg = 250, Ativo = true },
            new PontoColeta { Id = 3, Nome = "Coleta Seletiva Parque Sul", Localizacao = "Parque Sul - Portao 2", CapacidadeMaximaKg = 350, CapacidadeAtualKg = 40, Ativo = true }
        );

        context.TiposResiduo.AddRange(
            new TipoResiduo { Id = 1, Nome = "Papel", Descricao = "Jornais, caixas, revistas e papel limpo.", Reciclavel = true },
            new TipoResiduo { Id = 2, Nome = "Plastico", Descricao = "Garrafas PET, embalagens plasticas e sacolas limpas.", Reciclavel = true },
            new TipoResiduo { Id = 3, Nome = "Vidro", Descricao = "Garrafas, potes e frascos de vidro.", Reciclavel = true },
            new TipoResiduo { Id = 4, Nome = "Metal", Descricao = "Latas, tampas e pequenos itens metalicos.", Reciclavel = true },
            new TipoResiduo { Id = 5, Nome = "Organico", Descricao = "Restos alimentares e residuos compostaveis.", Reciclavel = false }
        );

        context.SaveChanges();
    }
}
