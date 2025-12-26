using BookingApp.Application.Interfaces;
using BookingApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // This implements the IApplicationDbContext interface from your Application layer
    public DbSet<Booking> Bookings => Set<Booking>();


   
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Define primary key and constraints
        modelBuilder.Entity<Booking>().HasKey(x => x.Id);

        // Optional: Adding an index for performance on common lookups
        modelBuilder.Entity<Booking>()
            .HasIndex(x => new { x.ResourceId, x.StartTime, x.EndTime });
        // ۳. تعریف RowVersion برای جلوگیری از Race Condition (Concurrency)
        modelBuilder.Entity<Booking>()
            .Property(b => b.RowVersion)
            .IsRowVersion();

        base.OnModelCreating(modelBuilder);
    }
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await base.SaveChangesAsync(cancellationToken);
    }
}