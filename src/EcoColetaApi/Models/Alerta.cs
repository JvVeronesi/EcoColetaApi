using System.ComponentModel.DataAnnotations;

namespace EcoColetaApi.Models;

public class Alerta
{
    public int Id { get; set; }

    [Required]
    public int PontoColetaId { get; set; }

    [Required, MaxLength(300)]
    public string Mensagem { get; set; } = string.Empty;

    public DateTime DataAlerta { get; set; } = DateTime.UtcNow;

    [Required, MaxLength(30)]
    public string Status { get; set; } = "Pendente";

    public PontoColeta? PontoColeta { get; set; }
}
