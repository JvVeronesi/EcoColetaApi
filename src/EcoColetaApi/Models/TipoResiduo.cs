using System.ComponentModel.DataAnnotations;

namespace EcoColetaApi.Models;

public class TipoResiduo
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string Nome { get; set; } = string.Empty;

    [Required, MaxLength(250)]
    public string Descricao { get; set; } = string.Empty;

    public bool Reciclavel { get; set; }

    public ICollection<Residuo> Residuos { get; set; } = new List<Residuo>();
}
