using EcoColetaApi.Data;
using EcoColetaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoColetaApi.Repositories;

public class TipoResiduoRepository(EcoColetaDbContext context) : ITipoResiduoRepository
{
    public Task<TipoResiduo?> ObterPorIdAsync(int id) =>
        context.TiposResiduo.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
}
