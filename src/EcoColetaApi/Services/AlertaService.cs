using EcoColetaApi.Repositories;
using EcoColetaApi.ViewModels;

namespace EcoColetaApi.Services;

public class AlertaService(IAlertaRepository repository) : IAlertaService
{
    public async Task<PagedResultViewModel<AlertaViewModel>> ListarAsync(int pagina, int tamanhoPagina, string? status)
    {
        var (itens, total) = await repository.ListarPaginadoAsync(pagina, tamanhoPagina, status);

        return new PagedResultViewModel<AlertaViewModel>
        {
            Itens = itens.Select(x => new AlertaViewModel
            {
                Id = x.Id,
                PontoColetaId = x.PontoColetaId,
                NomePontoColeta = x.PontoColeta?.Nome ?? string.Empty,
                Mensagem = x.Mensagem,
                DataAlerta = x.DataAlerta,
                Status = x.Status
            }),
            Pagina = pagina,
            TamanhoPagina = tamanhoPagina,
            TotalItens = total
        };
    }
}
