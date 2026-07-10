using Microsoft.EntityFrameworkCore;
using OddsParser.Models.Entities;

namespace OddsParser.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() {}

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<EventEntity> Events { get; set; }
        public DbSet<MarketEntity> Markets { get; set; }
        public DbSet<SelectionEntity> Selections { get; set; }
        public DbSet<CompetitorEntity> Competitors { get; set; }
        public DbSet<ErrorEntity> Errors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EventEntity>(entity =>
            {
                entity.ToTable("events");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ExternalId).IsRequired();
                entity.HasIndex(e => e.ExternalId).IsUnique();

                entity.Property(e => e.EventDate).HasColumnType("timestamp with time zone");
                entity.Property(e => e.Name).HasMaxLength(500);

                entity.HasMany(e => e.Markets)
                      .WithOne(m => m.Event)
                      .HasForeignKey(m => m.EventId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Competitors)
                      .WithOne(c => c.Event)
                      .HasForeignKey(c => c.EventId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<MarketEntity>(entity =>
            {
                entity.ToTable("markets");
                entity.HasKey(m => m.Id);
                entity.Property(m => m.ExternalId).IsRequired();
                entity.HasIndex(m => m.ExternalId).IsUnique();

                entity.HasMany(m => m.Selections)
                      .WithOne(s => s.Market)
                      .HasForeignKey(s => s.MarketId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<SelectionEntity>(entity =>
            {
                entity.ToTable("selections");
                entity.HasKey(s => s.Id);
                entity.Property(s => s.ExternalId).IsRequired();
                entity.HasIndex(s => s.ExternalId).IsUnique();
                entity.Property(s => s.Price).HasPrecision(18, 6);
            });

            modelBuilder.Entity<CompetitorEntity>(entity =>
            {
                entity.ToTable("competitors");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.ExternalId).IsRequired();
                entity.HasIndex(c => new { c.EventId, c.ExternalId }).IsUnique();
            });

            modelBuilder.Entity<ErrorEntity>(entity =>
            {
                entity.ToTable("errors");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ErrorMessage).IsRequired();
                entity.HasOne(e => e.Event)
                      .WithMany()
                      .HasForeignKey(e => e.EventId)
                      .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}