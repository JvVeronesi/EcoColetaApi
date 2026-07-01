namespace EcoColetaApi.ViewModels;

public class PagedResultViewModel<T>
{
    public IEnumerable<T> Itens { get; set; } = Enumerable.Empty<T>();
    public int Pagina { get; set; }
    public int TamanhoPagina { get; set; }
    public int TotalItens { get; set; }
    public int TotalPaginas => TamanhoPagina == 0 ? 0 : (int)Math.Ceiling(TotalItens / (double)TamanhoPagina);
}
