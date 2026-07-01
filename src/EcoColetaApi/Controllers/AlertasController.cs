using EcoColetaApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoColetaApi.Controllers;

[ApiController]
[Route("api/alertas")]
public class AlertasController(IAlertaService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 10,
        [FromQuery] string? status = null)
    {
        pagina = Math.Max(1, pagina);
        tamanhoPagina = Math.Clamp(tamanhoPagina, 1, 100);
        return Ok(await service.ListarAsync(pagina, tamanhoPagina, status));
    }
}
