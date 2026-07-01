using System.ComponentModel.DataAnnotations;

namespace EcoColetaApi.Models;

public class PontoColeta
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Localizacao { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal CapacidadeMaximaKg { get; set; }

    [Range(0, double.MaxValue)]
    public decimal CapacidadeAtualKg { get; set; }

    public bool Ativo { get; set; } = true;

    public ICollection<Residuo> Residuos { get; set; } = new List<Residuo>();
    public ICollection<Alerta> Alertas { get; set; } = new List<Alerta>();
    public ICollection<Coleta> Coletas { get; set; } = new List<Coleta>();
}
