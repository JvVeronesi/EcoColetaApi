using EcoColetaApi.Services;
using EcoColetaApi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoColetaApi.Controllers;

[ApiController]
[Route("api/residuos")]
public class ResiduosController(IResiduoService service) : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RegistrarResiduoViewModel request) =>
        Ok(await service.RegistrarAsync(request));
}
