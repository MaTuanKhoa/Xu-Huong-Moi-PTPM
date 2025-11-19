using DevExpress.ExpressApp.EFCore.DesignTime;
using Microsoft.EntityFrameworkCore;
using SimpleProjectManager.Module.BusinessObjects.SimpleProjectManager.Module.BusinessObjects;

namespace SimpleProjectManager.Module.BusinessObjects
{
    /// <summary>
    /// Cho phép DevExpress Model Editor lấy metadata EF Core ở design-time.
    /// Ưu tiên lấy chuỗi kết nối từ biến môi trường SIMPLEPM_CONNECTION_STRING.
    /// Nếu thiếu, fallback LocalDB để tránh lỗi khởi tạo DbContext.
    /// </summary>
    public class SimpleProjectManagerContextInitializer : DbContextTypesInfoInitializerBase
    {
        protected override DbContext CreateDbContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<SimpleProjectManagerEFCoreDbContext>();

            // 1) Đọc chuỗi kết nối từ biến môi trường (nên dùng ở môi trường thật)
            var cs = Environment.GetEnvironmentVariable("SIMPLEPM_CONNECTION_STRING");

            // 2) Fallback dev-local khi chưa cấu hình
            if (string.IsNullOrWhiteSpace(cs))
            {
                cs = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=SimpleProjectManager;Integrated Security=True;TrustServerCertificate=True;";
            }

            // Bật change-tracking proxies + SQL Server
            optionsBuilder
                .UseSqlServer(cs)
                .UseChangeTrackingProxies();

            return new SimpleProjectManagerEFCoreDbContext(optionsBuilder.Options);
        }
    }

    public class SimpleProjectManagerEFCoreDbContext : DbContext
    {
        public SimpleProjectManagerEFCoreDbContext(DbContextOptions<SimpleProjectManagerEFCoreDbContext> options)
            : base(options) { }

        // ===== DbSets =====
        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectTask> ProjectTasks { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<DemoTask> DemoTasks { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Note> Notes { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<PhoneNumber> PhoneNumbers { get; set; }

        /// <summary>
        /// Phòng trường hợp DbContext được tạo mà chưa cấu hình ở DI,
        /// ta vẫn đảm bảo có cấu hình tối thiểu và bật proxies.
        /// </summary>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var cs = Environment.GetEnvironmentVariable("SIMPLEPM_CONNECTION_STRING");
                if (string.IsNullOrWhiteSpace(cs))
                {
                    cs = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=SimpleProjectManager;Integrated Security=True;TrustServerCertificate=True;";
                }

                optionsBuilder
                    .UseSqlServer(cs)
                    .UseChangeTrackingProxies();
            }
            else
            {
                // Nếu đã cấu hình qua DI, vẫn bật proxies để phù hợp với XAF
                optionsBuilder.UseChangeTrackingProxies();
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ⚠️ Quan trọng: giúp EF Core lưu "original values" cho chiến lược notifications
            modelBuilder.HasChangeTrackingStrategy(
                ChangeTrackingStrategy.ChangingAndChangedNotificationsWithOriginalValues);

            base.OnModelCreating(modelBuilder);

            // Tránh vòng lặp cascade gây InvalidOperationException trong một số mô hình quan hệ
            foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                if (fk.DeleteBehavior == DeleteBehavior.ClientSetNull)
                    fk.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}
