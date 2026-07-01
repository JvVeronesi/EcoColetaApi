using EcoColetaApi.Models;

namespace EcoColetaApi.Repositories;

public interface IAlertaRepository
{
    Task<(IEnumerable<Alerta> Itens, int Total)> ListarPaginadoAsync(int pagina, int tamanhoPagina, string? status);
    Task<Alerta> AdicionarAsync(Alerta alerta);
    Task<bool> ExistePendenteParaPontoAsync(int pontoColetaId);
    Task<int> ContarPontosEmAlertaAsync();
    Task EncerrarPendentesPorPontoAsync(int pontoColetaId);
}
