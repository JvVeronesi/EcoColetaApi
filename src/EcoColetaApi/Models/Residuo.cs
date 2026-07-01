using System.ComponentModel.DataAnnotations;

namespace EcoColetaApi.Models;

public class Residuo
{
    public int Id { get; set; }

    [Required]
    public int PontoColetaId { get; set; }

    [Required]
    public int TipoResiduoId { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal QuantidadeKg { get; set; }

    public DateTime DataRegistro { get; set; } = DateTime.UtcNow;

    public PontoColeta? PontoColeta { get; set; }
    public TipoResiduo? TipoResiduo { get; set; }
}
