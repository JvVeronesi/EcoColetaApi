using EcoColetaApi.Data;
using EcoColetaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoColetaApi.Repositories;

public class PontoColetaRepository(EcoColetaDbContext context) : IPontoColetaRepository
{
    public async Task<(IEnumerable<PontoColeta> Itens, int Total)> ListarPaginadoAsync(int pagina, int tamanhoPagina)
    {
        var query = context.PontosColeta.AsNoTracking().OrderBy(x => x.Nome);
        var total = await query.CountAsync();
        var itens = await query.Skip((pagina - 1) * tamanhoPagina).Take(tamanhoPagina).ToListAsync();
        return (itens, total);
    }

    public Task<int> ContarAsync() => context.PontosColeta.CountAsync();

    public Task<PontoColeta?> ObterPorIdAsync(int id) =>
        context.PontosColeta.FirstOrDefaultAsync(x => x.Id == id);

    public async Task AtualizarAsync(PontoColeta pontoColeta)
    {
        context.PontosColeta.Update(pontoColeta);
        await context.SaveChangesAsync();
    }
}
