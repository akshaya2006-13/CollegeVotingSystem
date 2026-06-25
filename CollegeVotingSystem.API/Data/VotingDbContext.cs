using Microsoft.EntityFrameworkCore;
using CollegeVotingSystem.API.Models;

namespace CollegeVotingSystem.API.Data;

public class VotingDbContext : DbContext
{
    public VotingDbContext(DbContextOptions<VotingDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    public DbSet<Vote> Votes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(x => x.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(x => x.CollegeId)
            .IsUnique();

        modelBuilder.Entity<Vote>()
            .HasIndex(x => x.VoterId)
            .IsUnique();
    }
}