using EcoColetaApi.Repositories;
using EcoColetaApi.ViewModels;

namespace EcoColetaApi.Services;

public class DashboardService(
    IResiduoRepository residuoRepository,
    IPontoColetaRepository pontoRepository,
    IAlertaRepository alertaRepository) : IDashboardService
{
    public async Task<DashboardResumoViewModel> ObterResumoAsync()
    {
        var residuos = await residuoRepository.ListarComTipoAsync();

        return new DashboardResumoViewModel
        {
            TotalResiduosRegistrados = await residuoRepository.ContarAsync(),
            TotalPontosColeta = await pontoRepository.ContarAsync(),
            PontosEmAlerta = await alertaRepository.ContarPontosEmAlertaAsync(),
            QuantidadeTotalColetadaPorTipoResiduo = residuos
                .GroupBy(x => new { x.TipoResiduoId, Nome = x.TipoResiduo!.Nome })
                .Select(x => new TotalPorTipoResiduoViewModel
                {
                    TipoResiduoId = x.Key.TipoResiduoId,
                    TipoResiduo = x.Key.Nome,
                    QuantidadeTotalKg = x.Sum(r => r.QuantidadeKg)
                })
                .OrderByDescending(x => x.QuantidadeTotalKg)
        };
    }
}
