using System.ComponentModel.DataAnnotations;

namespace EcoColetaApi.Models;

public class Coleta
{
    public int Id { get; set; }

    [Required]
    public int PontoColetaId { get; set; }

    public DateTime DataColeta { get; set; } = DateTime.UtcNow;

    [Required, MaxLength(30)]
    public string Status { get; set; } = "Realizada";

    [MaxLength(300)]
    public string? Observacao { get; set; }

    public PontoColeta? PontoColeta { get; set; }
}
