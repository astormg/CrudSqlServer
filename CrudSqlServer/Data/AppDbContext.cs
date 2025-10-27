using CrudSqlServer.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudSqlServer.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Tabela Products
            modelBuilder.Entity<Product>().HasKey(p => p.Id);
            modelBuilder.Entity<Product>()
                .Property(p => p.Name)
                .HasMaxLength(120)
                .IsRequired();
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            // Tabela AuditLogs
            modelBuilder.Entity<AuditLog>().HasKey(a => a.Id);
            modelBuilder.Entity<AuditLog>()
                .Property(a => a.UserName)
                .HasMaxLength(100)
                .IsRequired();
            modelBuilder.Entity<AuditLog>()
                .Property(a => a.Action)
                .HasMaxLength(40)
                .IsRequired();
            modelBuilder.Entity<AuditLog>()
                .Property(a => a.Timestamp)
                .HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
