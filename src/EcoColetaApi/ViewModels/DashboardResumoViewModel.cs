namespace EcoColetaApi.ViewModels;

public class DashboardResumoViewModel
{
    public int TotalResiduosRegistrados { get; set; }
    public int TotalPontosColeta { get; set; }
    public int PontosEmAlerta { get; set; }
    public IEnumerable<TotalPorTipoResiduoViewModel> QuantidadeTotalColetadaPorTipoResiduo { get; set; } = Enumerable.Empty<TotalPorTipoResiduoViewModel>();
}

public class TotalPorTipoResiduoViewModel
{
    public int TipoResiduoId { get; set; }
    public string TipoResiduo { get; set; } = string.Empty;
    public decimal QuantidadeTotalKg { get; set; }
}
