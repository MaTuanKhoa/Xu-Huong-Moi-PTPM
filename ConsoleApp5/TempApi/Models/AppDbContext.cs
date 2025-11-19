using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace TempApi.Models;

public class AppDbContext : DbContext
{
    public DbSet<TemperatureReading> Readings => Set<TemperatureReading>();

    // DI constructor – bắt buộc để dùng AddDbContext
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Khai báo converter: DateTimeOffset -> long (binary)
        var converter = new DateTimeOffsetToBinaryConverter();

        modelBuilder.Entity<TemperatureReading>()
            .Property(p => p.Timestamp)
            .HasConversion(converter);

        base.OnModelCreating(modelBuilder);
    }
}
