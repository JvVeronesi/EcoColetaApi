namespace EcoColetaApi.ViewModels;

public class ResiduoViewModel
{
    public int Id { get; set; }
    public int PontoColetaId { get; set; }
    public int TipoResiduoId { get; set; }
    public decimal QuantidadeKg { get; set; }
    public DateTime DataRegistro { get; set; }
    public decimal CapacidadeAtualPontoKg { get; set; }
    public bool AlertaGerado { get; set; }
}
