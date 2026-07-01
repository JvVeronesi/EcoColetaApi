using EcoColetaApi.Models;

namespace EcoColetaApi.Repositories;

public interface ITipoResiduoRepository
{
    Task<TipoResiduo?> ObterPorIdAsync(int id);
}
