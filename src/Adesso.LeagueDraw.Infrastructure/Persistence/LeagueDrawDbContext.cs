using Adesso.LeagueDraw.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Adesso.LeagueDraw.Infrastructure.Persistence;

public sealed class LeagueDrawDbContext : DbContext
{
    public LeagueDrawDbContext(DbContextOptions<LeagueDrawDbContext> options)
        : base(options)
    {
    }

    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<DrawResult> DrawResults => Set<DrawResult>();
    public DbSet<DrawGroup> DrawGroups => Set<DrawGroup>();
    public DbSet<DrawGroupTeam> DrawGroupTeams => Set<DrawGroupTeam>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Country>(e =>
        {
            e.ToTable("Countries");
            e.HasKey(c => c.Id);
            e.Property(c => c.Name).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Team>(e =>
        {
            e.ToTable("Teams");
            e.HasKey(t => t.Id);
            e.Property(t => t.Name).HasMaxLength(100).IsRequired();
            e.HasOne(t => t.Country)
                .WithMany(c => c.Teams)
                .HasForeignKey(t => t.CountryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DrawResult>(e =>
        {
            e.ToTable("DrawResults");
            e.HasKey(d => d.Id);
            e.Property(d => d.DrawerFirstName).HasMaxLength(100).IsRequired();
            e.Property(d => d.DrawerLastName).HasMaxLength(100).IsRequired();
            e.HasMany(d => d.Groups)
                .WithOne(g => g.DrawResult)
                .HasForeignKey(g => g.DrawResultId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DrawGroup>(e =>
        {
            e.ToTable("DrawGroups");
            e.HasKey(g => g.Id);
            e.Property(g => g.GroupName).HasMaxLength(1).IsRequired();
            e.HasMany(g => g.DrawGroupTeams)
                .WithOne(t => t.DrawGroup)
                .HasForeignKey(t => t.DrawGroupId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DrawGroupTeam>(e =>
        {
            e.ToTable("DrawGroupTeams");
            e.HasKey(t => new { t.DrawGroupId, t.TeamId });
            e.HasOne(t => t.Team)
                .WithMany(t => t.DrawGroupTeams)
                .HasForeignKey(t => t.TeamId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
