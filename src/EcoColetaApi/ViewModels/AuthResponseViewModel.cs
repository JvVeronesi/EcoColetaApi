namespace EcoColetaApi.ViewModels;

public class AuthResponseViewModel
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiraEm { get; set; }
}
