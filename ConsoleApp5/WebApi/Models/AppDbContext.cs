using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace WebApi.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TemperatureReading> Readings => Set<TemperatureReading>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Giúp SQLite xử lý DateTimeOffset và dịch được so sánh trong SQL
        modelBuilder.Entity<TemperatureReading>()
            .Property(p => p.Timestamp)
            .HasConversion(new DateTimeOffsetToBinaryConverter());
    }
}
