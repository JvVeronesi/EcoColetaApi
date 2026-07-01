using EcoColetaApi.Data;
using EcoColetaApi.Models;

namespace EcoColetaApi.Repositories;

public class ColetaRepository(EcoColetaDbContext context) : IColetaRepository
{
    public async Task<Coleta> AdicionarAsync(Coleta coleta)
    {
        context.Coletas.Add(coleta);
        await context.SaveChangesAsync();
        return coleta;
    }
}
