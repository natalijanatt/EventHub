using EventHub.Api.App.Domain;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Api.App.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Attendee> Attendees => Set<Attendee>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<AppUser> Users => Set<AppUser>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Venue
        modelBuilder.Entity<Venue>()
            .Property(v => v.Name)
            .HasMaxLength(200)
            .IsRequired();

        modelBuilder.Entity<Venue>()
            .HasMany(v => v.Events)
            .WithOne(e => e.Venue!)
            .HasForeignKey(e => e.VenueId)
            .OnDelete(DeleteBehavior.Restrict);

        // Event
        modelBuilder.Entity<Event>()
            .Property(e => e.Title)
            .HasMaxLength(200)
            .IsRequired();

        modelBuilder.Entity<Event>()
            .HasMany(e => e.Reservations)
            .WithOne(r => r.Event!)
            .HasForeignKey(r => r.EventId)
            .OnDelete(DeleteBehavior.Restrict);

        // Attendee
        modelBuilder.Entity<Attendee>()
            .Property(a => a.Email)
            .HasMaxLength(320)
            .IsRequired();

        modelBuilder.Entity<Attendee>()
            .HasIndex(a => a.Email)
            .IsUnique();

        modelBuilder.Entity<Attendee>()
            .HasMany(a => a.Reservations)
            .WithOne(r => r.Attendee!)
            .HasForeignKey(r => r.AttendeeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Reservation
        modelBuilder.Entity<Reservation>()
            .Property(r => r.Status)
            .HasConversion<int>();

        // Spreči duplu AKTIVNU rezervaciju (EventId + AttendeeId + Status)
        modelBuilder.Entity<Reservation>()
            .HasIndex(r => new { r.EventId, r.AttendeeId, r.Status })
            .IsUnique();

        modelBuilder.Entity<AppUser>()
            .Property(u => u.Email)
            .HasMaxLength(320)
            .IsRequired();

        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<AppUser>()
            .Property(u => u.FullName)
            .HasMaxLength(200)
            .IsRequired();


        base.OnModelCreating(modelBuilder);
    }
}
