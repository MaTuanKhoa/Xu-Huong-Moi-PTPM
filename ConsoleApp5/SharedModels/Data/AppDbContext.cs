using Microsoft.EntityFrameworkCore;
using SharedModels.Models;

namespace SharedModels.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TemperatureReading> Readings => Set<TemperatureReading>();
}
