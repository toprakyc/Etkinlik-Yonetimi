
using GHAssessment.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace GHAssessment.Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Event> Events { get; set; }
    public DbSet<Participant> Participants { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Event>()
            .HasKey(e => e.Id);

        modelBuilder.Entity<Participant>()
            .HasKey(p => p.Id);

        modelBuilder.Entity<Participant>()
            .HasIndex(p => p.Email)
            .IsUnique();

        modelBuilder.Entity<Event>()
            .HasMany(e => e.Participants)
            .WithMany(p => p.Events)
            .UsingEntity(j => j.ToTable("EventParticipants"));
    }
}
