using EcoColetaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoColetaApi.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<EcoColetaDbContext>();

        if (await context.TiposResiduo.CountAsync() == 0)
        {
            context.TiposResiduo.AddRange(
                new TipoResiduo { Nome = "Papel", Descricao = "Jornais, caixas, revistas e papel limpo.", Reciclavel = true },
                new TipoResiduo { Nome = "Plastico", Descricao = "Garrafas PET, embalagens plasticas e sacolas limpas.", Reciclavel = true },
                new TipoResiduo { Nome = "Vidro", Descricao = "Garrafas, potes e frascos de vidro.", Reciclavel = true },
                new TipoResiduo { Nome = "Metal", Descricao = "Latas, tampas e pequenos itens metalicos.", Reciclavel = true },
                new TipoResiduo { Nome = "Organico", Descricao = "Restos alimentares e residuos compostaveis.", Reciclavel = false }
            );
        }

        if (await context.PontosColeta.CountAsync() == 0)
        {
            context.PontosColeta.AddRange(
                new PontoColeta { Nome = "Ecoponto Centro", Localizacao = "Rua das Flores, 100 - Centro", CapacidadeMaximaKg = 500, CapacidadeAtualKg = 120, Ativo = true },
                new PontoColeta { Nome = "Estacao Verde Zona Norte", Localizacao = "Av. Sustentavel, 850 - Zona Norte", CapacidadeMaximaKg = 800, CapacidadeAtualKg = 250, Ativo = true },
                new PontoColeta { Nome = "Coleta Seletiva Parque Sul", Localizacao = "Parque Sul - Portao 2", CapacidadeMaximaKg = 350, CapacidadeAtualKg = 40, Ativo = true }
            );
        }

        await context.SaveChangesAsync();
    }
}
