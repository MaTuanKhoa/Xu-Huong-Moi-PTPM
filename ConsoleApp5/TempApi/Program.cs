// Program.cs (TempApi)
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TempApi.Models; // AppDbContext + TemperatureReading

var builder = WebApplication.CreateBuilder(args);

// 🔹 Tạo đường dẫn tuyệt đối tới file SQLite trong ServerApp
var dbPath = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "ServerApp", "temperature.db")
);

// 🔹 Đăng ký EF Core DbContext (DI)
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite($"Data Source={dbPath}")
);

// 🔹 Swagger để test API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// 🔹 GET /readings?from=...&to=...
app.MapGet("/readings", async (AppDbContext db, string? from, string? to) =>
{
    try
    {
        DateTimeOffset? f = DateTimeOffset.TryParse(from, out var fv) ? fv : null;
        DateTimeOffset? t = DateTimeOffset.TryParse(to, out var tv) ? tv : null;

        // Lấy hết rồi lọc trong memory (tránh lỗi LINQ to SQL không dịch được DateTimeOffset)
        var data = await db.Readings
            .AsNoTracking()
            .OrderBy(x => x.Timestamp)
            .ToListAsync();

        if (f is not null) data = data.Where(x => x.Timestamp >= f.Value).ToList();
        if (t is not null) data = data.Where(x => x.Timestamp <= t.Value).ToList();

        return Results.Ok(data);
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

// 🔹 GET /latest
app.MapGet("/latest", async (AppDbContext db) =>
{
    var item = await db.Readings
        .OrderByDescending(x => x.Timestamp)
        .FirstOrDefaultAsync();

    return item is null ? Results.NoContent() : Results.Ok(item);
});

app.Run();
