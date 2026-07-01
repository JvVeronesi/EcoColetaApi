namespace EcoColetaApi.ViewModels;

public class PontoColetaViewModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Localizacao { get; set; } = string.Empty;
    public decimal CapacidadeMaximaKg { get; set; }
    public decimal CapacidadeAtualKg { get; set; }
    public decimal PercentualOcupacao { get; set; }
    public bool Ativo { get; set; }
}
