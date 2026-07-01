using System.ComponentModel.DataAnnotations;

namespace EcoColetaApi.ViewModels;

public class RegistrarResiduoViewModel
{
    [Required]
    public int PontoColetaId { get; set; }

    [Required]
    public int TipoResiduoId { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero.")]
    public decimal QuantidadeKg { get; set; }
}
