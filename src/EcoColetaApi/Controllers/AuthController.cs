using EcoColetaApi.Services;
using EcoColetaApi.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EcoColetaApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService service) : ControllerBase
{
    [HttpPost("token")]
    public IActionResult Token([FromBody] AuthRequestViewModel request) =>
        Ok(service.GerarToken(request));
}
