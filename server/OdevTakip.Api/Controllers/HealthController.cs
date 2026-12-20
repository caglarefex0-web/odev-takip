using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OdevTakip.Api.Data;

namespace OdevTakip.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var dbOk = await db.Database.CanConnectAsync();
        return Ok(new { status = "ok", database = dbOk ? "bağlı" : "bağlanamadı", time = DateTime.UtcNow });
    }
}
