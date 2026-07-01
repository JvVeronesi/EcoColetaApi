using EcoColetaApi.Data;
using EcoColetaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoColetaApi.Repositories;

public class AlertaRepository(EcoColetaDbContext context) : IAlertaRepository
{
    public async Task<(IEnumerable<Alerta> Itens, int Total)> ListarPaginadoAsync(int pagina, int tamanhoPagina, string? status)
    {
        var query = context.Alertas.AsNoTracking().Include(x => x.PontoColeta).AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        query = query.OrderByDescending(x => x.DataAlerta);
        var total = await query.CountAsync();
        var itens = await query.Skip((pagina - 1) * tamanhoPagina).Take(tamanhoPagina).ToListAsync();
        return (itens, total);
    }

    public async Task<Alerta> AdicionarAsync(Alerta alerta)
    {
        context.Alertas.Add(alerta);
        await context.SaveChangesAsync();
        return alerta;
    }

    public async Task<bool> ExistePendenteParaPontoAsync(int pontoColetaId) =>
        await context.Alertas.CountAsync(x => x.PontoColetaId == pontoColetaId && x.Status == "Pendente") > 0;

    public Task<int> ContarPontosEmAlertaAsync() =>
        context.Alertas.Where(x => x.Status == "Pendente").Select(x => x.PontoColetaId).Distinct().CountAsync();

    public async Task EncerrarPendentesPorPontoAsync(int pontoColetaId)
    {
        var alertas = await context.Alertas
            .Where(x => x.PontoColetaId == pontoColetaId && x.Status == "Pendente")
            .ToListAsync();

        foreach (var alerta in alertas)
        {
            alerta.Status = "Encerrado";
        }

        await context.SaveChangesAsync();
    }
}
