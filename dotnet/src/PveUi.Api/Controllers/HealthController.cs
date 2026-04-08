using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PveUi.Api.Controllers;

[ApiController]
[Route("api/system")]
public sealed class HealthController : ControllerBase
{
    [HttpGet("ping")]
    [AllowAnonymous]
    public IActionResult Ping()
    {
        return Ok(new
        {
            ok = true,
            service = "pveui-dotnet-api",
            utc = DateTime.UtcNow
        });
    }
}
