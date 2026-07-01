using EcoColetaApi.ViewModels;

namespace EcoColetaApi.Services;

public interface IDashboardService
{
    Task<DashboardResumoViewModel> ObterResumoAsync();
}
