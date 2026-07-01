using System.ComponentModel.DataAnnotations;

namespace EcoColetaApi.ViewModels;

public class AuthRequestViewModel
{
    [Required]
    public string Usuario { get; set; } = string.Empty;

    [Required]
    public string Senha { get; set; } = string.Empty;
}
