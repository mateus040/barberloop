using Cadeira.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Cadeira.Data;

public sealed class ShopDb(DbContextOptions<ShopDb> options) : DbContext(options)
{
    public DbSet<Shop> Shops => Set<Shop>();
    public DbSet<Member> Members => Set<Member>();
    public IQueryable<T> ForShop<T>(Guid shop) where T : class, IShopRecord => Set<T>().Where(x => x.ShopId == shop);

    protected override void OnModelCreating(ModelBuilder m)
    {
        m.Entity<Shop>().Property(x => x.Slug).HasMaxLength(80);
        m.Entity<Shop>().HasIndex(x => x.Slug).IsUnique();
        Tenant<Member>(m); Tenant<Barber>(m); Tenant<Service>(m); Tenant<Qualification>(m);
        Tenant<Shift>(m); Tenant<Block>(m); Tenant<Appointment>(m); Tenant<AppointmentEvent>(m); Tenant<Subscription>(m);
        m.Entity<Subscription>().HasKey(x => x.ShopId);
        m.Entity<Member>().Property(x => x.Email).HasMaxLength(254);
        m.Entity<Member>().HasIndex(x => new { x.ShopId, x.Email }).IsUnique();
        m.Entity<Service>().Property(x => x.Price).HasPrecision(12, 2);
        m.Entity<Appointment>().Property(x => x.Price).HasPrecision(12, 2);
        m.Entity<Appointment>().Property(x => x.RequestKey).HasMaxLength(80);
        m.Entity<Appointment>().HasIndex(x => new { x.ShopId, x.RequestKey }).IsUnique().HasFilter("[RequestKey] IS NOT NULL");
        m.Entity<Appointment>().HasIndex(x => new { x.ShopId, x.BarberId, x.StartUtc });
        m.Entity<Barber>().HasAlternateKey(x => new { x.ShopId, x.Id });
        m.Entity<Service>().HasAlternateKey(x => new { x.ShopId, x.Id });
        m.Entity<Appointment>().HasAlternateKey(x => new { x.ShopId, x.Id });
        m.Entity<Appointment>().HasOne<Barber>().WithMany().HasForeignKey(x => new { x.ShopId, x.BarberId }).HasPrincipalKey(x => new { x.ShopId, x.Id }).OnDelete(DeleteBehavior.NoAction);
        m.Entity<Appointment>().HasOne<Service>().WithMany().HasForeignKey(x => new { x.ShopId, x.ServiceId }).HasPrincipalKey(x => new { x.ShopId, x.Id }).OnDelete(DeleteBehavior.NoAction);
        m.Entity<AppointmentEvent>().HasOne<Appointment>().WithMany().HasForeignKey(x => new { x.ShopId, x.AppointmentId }).HasPrincipalKey(x => new { x.ShopId, x.Id }).OnDelete(DeleteBehavior.NoAction);
        m.Entity<Qualification>().HasOne<Barber>().WithMany().HasForeignKey(x => new { x.ShopId, x.BarberId }).HasPrincipalKey(x => new { x.ShopId, x.Id }).OnDelete(DeleteBehavior.NoAction);
        m.Entity<Qualification>().HasOne<Service>().WithMany().HasForeignKey(x => new { x.ShopId, x.ServiceId }).HasPrincipalKey(x => new { x.ShopId, x.Id }).OnDelete(DeleteBehavior.NoAction);
        m.Entity<Qualification>().HasIndex(x => new { x.ShopId, x.BarberId, x.ServiceId }).IsUnique();
    }

    private static void Tenant<T>(ModelBuilder m) where T : class, IShopRecord =>
        m.Entity<T>().HasOne<Shop>().WithMany().HasForeignKey(x => x.ShopId).OnDelete(DeleteBehavior.NoAction);

    public async Task<IDbContextTransaction> LockShop(Guid id, CancellationToken ct)
    {
        var tx = await Database.BeginTransactionAsync(ct);
        try
        {
            var key = $"cadeira-shop-{id:N}";
            await Database.ExecuteSqlInterpolatedAsync($"""
                DECLARE @result int;
                EXEC @result = sys.sp_getapplock @Resource={key}, @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=4000;
                IF @result < 0 THROW 51001, 'Agenda lock unavailable', 1;
                """, ct);
            return tx;
        }
        catch
        {
            await tx.DisposeAsync();
            throw;
        }
    }
}
