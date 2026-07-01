using EcoColetaApi.Data;
using EcoColetaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoColetaApi.Repositories;

public class ResiduoRepository(EcoColetaDbContext context) : IResiduoRepository
{
    public async Task<Residuo> AdicionarAsync(Residuo residuo)
    {
        context.Residuos.Add(residuo);
        await context.SaveChangesAsync();
        return residuo;
    }

    public Task<int> ContarAsync() => context.Residuos.CountAsync();

    public async Task<IEnumerable<Residuo>> ListarComTipoAsync() =>
        await context.Residuos.AsNoTracking().Include(x => x.TipoResiduo).ToListAsync();
}
