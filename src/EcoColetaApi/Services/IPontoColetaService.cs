using EcoColetaApi.ViewModels;

namespace EcoColetaApi.Services;

public interface IPontoColetaService
{
    Task<PagedResultViewModel<PontoColetaViewModel>> ListarAsync(int pagina, int tamanhoPagina);
}
