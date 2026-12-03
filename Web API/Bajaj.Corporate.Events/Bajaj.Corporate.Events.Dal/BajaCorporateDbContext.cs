using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;
using System.Security.Principal;

namespace Bajaj.Corporate.Events.Dal;

public class BajaCorporateDbContext : DbContext
{
    public BajaCorporateDbContext()
    {
        
    }
    public BajaCorporateDbContext(DbContextOptions<BajaCorporateDbContext> options): base(options)
    {
        
    }
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Organization> Organizations { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<EventCategory> EventCategories { get; set; }
    public DbSet<Venue> Venues { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<EventSession> EventSessions { get; set; }
    public DbSet<EventRegistration> EventRegistrations { get; set; }
    public DbSet<EventFeedback> EventFeedbacks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=LAPTOP-01CAJ9DT\\SQLEXPRESS;Database=BajajEventsDb;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Organization>(entity =>
        {
            entity.HasIndex(o => o.Domain).IsUnique();
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasOne(d => d.Organization)
                  .WithMany(o => o.Departments)
                  .HasForeignKey(d => d.OrganizationId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasIndex(e => e.EmployeeCode).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.UserId).IsUnique();
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(e => e.Organization)
                  .WithMany(o => o.Employees)
                  .HasForeignKey(e => e.OrganizationId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Department)
                  .WithMany(d => d.Employees)
                  .HasForeignKey(e => e.DepartmentId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.User)
                  .WithOne(u => u.Employee)
                  .HasForeignKey<Employee>(e => e.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EventCategory>(entity =>
        {
            entity.HasOne(ec => ec.Organization)
                  .WithMany(o => o.EventCategories)
                  .HasForeignKey(ec => ec.OrganizationId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Venue>(entity =>
        {
            entity.Property(v => v.LocationType)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            entity.HasOne(v => v.Organization)
                  .WithMany(o => o.Venues)
                  .HasForeignKey(v => v.OrganizationId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.Property(e => e.Status)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            entity.Property(e => e.IsMandatory).HasDefaultValue(false);

            entity.HasOne(e => e.Organization)
                  .WithMany(o => o.Events)
                  .HasForeignKey(e => e.OrganizationId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Events)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Venue)
                  .WithMany(v => v.Events)
                  .HasForeignKey(e => e.VenueId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Organizer)
                  .WithMany(emp => emp.OrganizedEvents)
                  .HasForeignKey(e => e.OrganizerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EventSession>(entity =>
        {
            entity.HasOne(es => es.Event)
                  .WithMany(e => e.Sessions)
                  .HasForeignKey(es => es.EventId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EventRegistration>(entity =>
        {
            entity.HasIndex(er => er.QrCodeToken).IsUnique();

            entity.Property(er => er.Status)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            entity.HasOne(er => er.Event)
                  .WithMany(e => e.Registrations)
                  .HasForeignKey(er => er.EventId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(er => er.Employee)
                  .WithMany(emp => emp.EventRegistrations)
                  .HasForeignKey(er => er.EmployeeId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EventFeedback>(entity =>
        {
            entity.HasOne(ef => ef.Event)
                  .WithMany(e => e.Feedbacks)
                  .HasForeignKey(ef => ef.EventId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ef => ef.Employee)
                  .WithMany(emp => emp.EventFeedbacks)
                  .HasForeignKey(ef => ef.EmployeeId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
