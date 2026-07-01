using EcoColetaApi.Services;
using EcoColetaApi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoColetaApi.Controllers;

[ApiController]
[Route("api/coletas")]
public class ColetasController(IColetaService service) : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RegistrarColetaViewModel request) =>
        Ok(await service.RegistrarAsync(request));
}
