using EcoColetaApi.Models;
using EcoColetaApi.Repositories;
using EcoColetaApi.ViewModels;

namespace EcoColetaApi.Services;

public class ColetaService(
    IColetaRepository coletaRepository,
    IPontoColetaRepository pontoRepository,
    IAlertaRepository alertaRepository) : IColetaService
{
    public async Task<ColetaViewModel> RegistrarAsync(RegistrarColetaViewModel request)
    {
        var ponto = await pontoRepository.ObterPorIdAsync(request.PontoColetaId)
            ?? throw new KeyNotFoundException("Ponto de coleta nao encontrado.");

        var coleta = await coletaRepository.AdicionarAsync(new Coleta
        {
            PontoColetaId = request.PontoColetaId,
            DataColeta = DateTime.UtcNow,
            Status = request.Status,
            Observacao = request.Observacao
        });

        if (request.Status.Equals("Realizada", StringComparison.OrdinalIgnoreCase))
        {
            ponto.CapacidadeAtualKg = 0;
            await pontoRepository.AtualizarAsync(ponto);
            await alertaRepository.EncerrarPendentesPorPontoAsync(ponto.Id);
        }

        return new ColetaViewModel
        {
            Id = coleta.Id,
            PontoColetaId = coleta.PontoColetaId,
            DataColeta = coleta.DataColeta,
            Status = coleta.Status,
            Observacao = coleta.Observacao
        };
    }
}
