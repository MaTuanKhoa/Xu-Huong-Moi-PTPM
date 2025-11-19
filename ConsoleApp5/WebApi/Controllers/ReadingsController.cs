using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ReadingsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReadingsController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// GET /api/readings?from=...&to=...
    /// from/to có thể là ISO-8601 hoặc trống. Nếu trống: trả "1 giờ gần nhất".
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TemperatureReading>>> Get([FromQuery] string? from, [FromQuery] string? to)
    {
        try
        {
            var now = DateTimeOffset.UtcNow;
            DateTimeOffset f = DateTimeOffset.TryParse(from, out var fv) ? fv : now.AddHours(-1);
            DateTimeOffset t = DateTimeOffset.TryParse(to, out var tv) ? tv : now;

            // Do đã có ValueConverter, SQLite có thể dịch so sánh DateTimeOffset -> OK
            var data = await _db.Readings
                .AsNoTracking()
                .Where(x => x.Timestamp >= f && x.Timestamp <= t)
                .OrderBy(x => x.Timestamp)
                .ToListAsync();

            return Ok(data);
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    /// <summary>
    /// GET /api/readings/latest
    /// Trả về bản ghi mới nhất (204 nếu chưa có dữ liệu).
    /// </summary>
    [HttpGet("latest")]
    public async Task<ActionResult<TemperatureReading>> GetLatest()
    {
        var item = await _db.Readings
            .AsNoTracking()
            .OrderByDescending(x => x.Timestamp)
            .FirstOrDefaultAsync();

        if (item is null) return NoContent();
        return Ok(item);
    }
}

