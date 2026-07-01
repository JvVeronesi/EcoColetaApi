using EcoColetaApi.ViewModels;

namespace EcoColetaApi.Services;

public interface IAuthService
{
    AuthResponseViewModel GerarToken(AuthRequestViewModel request);
}
