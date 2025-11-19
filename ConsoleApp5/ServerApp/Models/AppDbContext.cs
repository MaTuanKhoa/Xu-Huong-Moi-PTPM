using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ServerApp.Models;

public class AppDbContext : DbContext
{
    public DbSet<TemperatureReading> Readings => Set<TemperatureReading>();

    // Constructor rỗng để ServerApp "new" trực tiếp
    public AppDbContext() { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // 🔒 dùng đúng cùng đường dẫn tuyệt đối với TempApi
            var dbPath = Path.GetFullPath(
     Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "ServerApp", "temperature.db")
 );

            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // (không bắt buộc) giúp SQLite xử lý DateTimeOffset tốt hơn
        modelBuilder.Entity<TemperatureReading>()
            .Property(p => p.Timestamp)
            .HasConversion(new DateTimeOffsetToBinaryConverter());
    }
}
