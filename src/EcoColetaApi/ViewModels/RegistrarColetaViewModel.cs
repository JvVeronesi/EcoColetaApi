using System.ComponentModel.DataAnnotations;

namespace EcoColetaApi.ViewModels;

public class RegistrarColetaViewModel
{
    [Required]
    public int PontoColetaId { get; set; }

    [Required, MaxLength(30)]
    public string Status { get; set; } = "Realizada";

    [MaxLength(300)]
    public string? Observacao { get; set; }
}
