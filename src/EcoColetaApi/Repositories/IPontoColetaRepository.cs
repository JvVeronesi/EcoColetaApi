using EcoColetaApi.Models;

namespace EcoColetaApi.Repositories;

public interface IPontoColetaRepository
{
    Task<(IEnumerable<PontoColeta> Itens, int Total)> ListarPaginadoAsync(int pagina, int tamanhoPagina);
    Task<int> ContarAsync();
    Task<PontoColeta?> ObterPorIdAsync(int id);
    Task AtualizarAsync(PontoColeta pontoColeta);
}
