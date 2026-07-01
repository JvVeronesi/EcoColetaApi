using EcoColetaApi.ViewModels;

namespace EcoColetaApi.Services;

public interface IColetaService
{
    Task<ColetaViewModel> RegistrarAsync(RegistrarColetaViewModel request);
}
