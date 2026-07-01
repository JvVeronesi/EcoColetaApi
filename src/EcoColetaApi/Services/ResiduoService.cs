using EcoColetaApi.Models;
using EcoColetaApi.Repositories;
using EcoColetaApi.ViewModels;

namespace EcoColetaApi.Services;

public class ResiduoService(
    IPontoColetaRepository pontoRepository,
    ITipoResiduoRepository tipoRepository,
    IResiduoRepository residuoRepository,
    IAlertaRepository alertaRepository) : IResiduoService
{
    public async Task<ResiduoViewModel> RegistrarAsync(RegistrarResiduoViewModel request)
    {
        if (request.QuantidadeKg <= 0)
        {
            throw new ArgumentException("A quantidade deve ser maior que zero.");
        }

        var ponto = await pontoRepository.ObterPorIdAsync(request.PontoColetaId)
            ?? throw new KeyNotFoundException("Ponto de coleta nao encontrado.");

        _ = await tipoRepository.ObterPorIdAsync(request.TipoResiduoId)
            ?? throw new KeyNotFoundException("Tipo de residuo nao encontrado.");

        var residuo = await residuoRepository.AdicionarAsync(new Residuo
        {
            PontoColetaId = request.PontoColetaId,
            TipoResiduoId = request.TipoResiduoId,
            QuantidadeKg = request.QuantidadeKg,
            DataRegistro = DateTime.UtcNow
        });

        ponto.CapacidadeAtualKg += request.QuantidadeKg;
        await pontoRepository.AtualizarAsync(ponto);

        var percentual = ponto.CapacidadeMaximaKg == 0 ? 0 : (ponto.CapacidadeAtualKg / ponto.CapacidadeMaximaKg) * 100;
        var alertaGerado = false;

        if (percentual > 80 && !await alertaRepository.ExistePendenteParaPontoAsync(ponto.Id))
        {
            await alertaRepository.AdicionarAsync(new Alerta
            {
                PontoColetaId = ponto.Id,
                Mensagem = $"Ponto de coleta {ponto.Nome} ultrapassou 80% da capacidade maxima.",
                DataAlerta = DateTime.UtcNow,
                Status = "Pendente"
            });
            alertaGerado = true;
        }

        return new ResiduoViewModel
        {
            Id = residuo.Id,
            PontoColetaId = residuo.PontoColetaId,
            TipoResiduoId = residuo.TipoResiduoId,
            QuantidadeKg = residuo.QuantidadeKg,
            DataRegistro = residuo.DataRegistro,
            CapacidadeAtualPontoKg = ponto.CapacidadeAtualKg,
            AlertaGerado = alertaGerado
        };
    }
}
