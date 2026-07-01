using EcoColetaApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoColetaApi.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController(IDashboardService service) : ControllerBase
{
    [HttpGet("resumo")]
    public async Task<IActionResult> Resumo() => Ok(await service.ObterResumoAsync());
}
