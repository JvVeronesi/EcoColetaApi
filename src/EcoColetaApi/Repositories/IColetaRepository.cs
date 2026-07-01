using EcoColetaApi.Models;

namespace EcoColetaApi.Repositories;

public interface IColetaRepository
{
    Task<Coleta> AdicionarAsync(Coleta coleta);
}
