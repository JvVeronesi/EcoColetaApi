namespace EcoColetaApi.ViewModels;

public class ColetaViewModel
{
    public int Id { get; set; }
    public int PontoColetaId { get; set; }
    public DateTime DataColeta { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Observacao { get; set; }
}
