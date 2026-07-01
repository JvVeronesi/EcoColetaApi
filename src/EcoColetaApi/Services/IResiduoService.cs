using EcoColetaApi.ViewModels;

namespace EcoColetaApi.Services;

public interface IResiduoService
{
    Task<ResiduoViewModel> RegistrarAsync(RegistrarResiduoViewModel request);
}
