using EcoColetaApi.ViewModels;

namespace EcoColetaApi.Services;

public interface IAlertaService
{
    Task<PagedResultViewModel<AlertaViewModel>> ListarAsync(int pagina, int tamanhoPagina, string? status);
}
