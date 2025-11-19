using Microsoft.EntityFrameworkCore;
using WebApi.Models;

var builder = WebApplication.CreateBuilder(args);

// TẠM THỜI: đường dẫn tuyệt đối để thử
var dbPath = @"C:\Users\ASUS\source\repos\ConsoleApp5\ServerApp\temperature.db";
Console.WriteLine($"[WebApi] DB path = {dbPath}");

// Đảm bảo thư mục cha tồn tại (nếu bạn để đường dẫn vào thư mục mới)
Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite($"Data Source={dbPath};Cache=Shared")
);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
