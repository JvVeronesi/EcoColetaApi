using EcoColetaApi.Models;

namespace EcoColetaApi.Repositories;

public interface IResiduoRepository
{
    Task<Residuo> AdicionarAsync(Residuo residuo);
    Task<int> ContarAsync();
    Task<IEnumerable<Residuo>> ListarComTipoAsync();
}
