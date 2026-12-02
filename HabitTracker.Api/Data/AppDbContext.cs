using HabitTracker.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Api.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)

    { 
    }

    public DbSet<Habit> Habits => Set<Habit>();
    public DbSet<HabitCompletion> HabitCompletions => Set<HabitCompletion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Habit>(entity =>
        {
            entity.HasKey(h => h.Id);

            entity.Property(h => h.Title)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(h => h.Description)
                .HasMaxLength(500);

            entity.Property(h => h.TargetDaysPerWeek)
                .IsRequired();

            entity.Property(h => h.CreatedAtUtc)
                .IsRequired();

            entity.HasMany(h => h.Completions)
            .WithOne(c => c.Habit)
            .HasForeignKey(c => c.HabitId)
            .OnDelete(DeleteBehavior.Cascade);

            entity.Navigation(h => h.Completions)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<HabitCompletion>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.CompletedAtUtc)
                .IsRequired();

            entity.Property(c => c.Note)
                .HasMaxLength(500);

            entity.HasIndex(c => new { c.HabitId, c.CompletedAtUtc })
                .IsUnique();
        });
    }
}

