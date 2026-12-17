using Microsoft.EntityFrameworkCore;
using VCC.Application.Common;
using VCC.Domain.Catalog;
using VCC.Domain.Common;
using VCC.Domain.Communication;
using VCC.Domain.Content;
using VCC.Domain.Identity;
using VCC.Domain.Sales;

namespace VCC.Infrastructure.Persistence;

/// <summary>COMMAND side: tracked entities + SaveChanges (used by command handlers).</summary>
public class VccDbContext(DbContextOptions<VccDbContext> options) : DbContext(options), IWriteDbContext
{
    public DbSet<AdminAccount> AdminAccounts => Set<AdminAccount>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<EmailLog> EmailLogs => Set<EmailLog>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        VccModel.Build(mb);
        mb.Entity<Product>().HasIndex(p => new { p.IsActive, p.Id });
    }
    protected override void ConfigureConventions(ModelConfigurationBuilder cb) => cb.Properties<DateTime>().HaveColumnType("datetime2(3)");

    public override Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        foreach (var e in ChangeTracker.Entries())
        {
            if (e.State == EntityState.Added && e.Entity is IHasCreatedAt c && c.CreatedAt == default) c.CreatedAt = now;
            if ((e.State == EntityState.Added || e.State == EntityState.Modified) && e.Entity is IHasUpdatedAt u) u.UpdatedAt = now;
        }
        return base.SaveChangesAsync(ct);
    }
}
