using EcoColetaApi.Repositories;
using EcoColetaApi.ViewModels;

namespace EcoColetaApi.Services;

public class PontoColetaService(IPontoColetaRepository repository) : IPontoColetaService
{
    public async Task<PagedResultViewModel<PontoColetaViewModel>> ListarAsync(int pagina, int tamanhoPagina)
    {
        var (itens, total) = await repository.ListarPaginadoAsync(pagina, tamanhoPagina);

        return new PagedResultViewModel<PontoColetaViewModel>
        {
            Itens = itens.Select(x => new PontoColetaViewModel
            {
                Id = x.Id,
                Nome = x.Nome,
                Localizacao = x.Localizacao,
                CapacidadeMaximaKg = x.CapacidadeMaximaKg,
                CapacidadeAtualKg = x.CapacidadeAtualKg,
                PercentualOcupacao = x.CapacidadeMaximaKg == 0 ? 0 : Math.Round((x.CapacidadeAtualKg / x.CapacidadeMaximaKg) * 100, 2),
                Ativo = x.Ativo
            }),
            Pagina = pagina,
            TamanhoPagina = tamanhoPagina,
            TotalItens = total
        };
    }
}
