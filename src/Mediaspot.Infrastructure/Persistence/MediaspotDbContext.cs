using Mediaspot.Domain.Assets;
using Mediaspot.Domain.Assets.ValueObjects;
using Mediaspot.Domain.Title;
using Mediaspot.Domain.Transcoding;
using Mediaspot.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Mediaspot.Infrastructure.Persistence;

public sealed class MediaspotDbContext(DbContextOptions<MediaspotDbContext> options) : DbContext(options)
{
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<TranscodeJob> TranscodeJobs => Set<TranscodeJob>();
    public DbSet<Title> Titles => Set<Title>(); // Add this line

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Asset>(b =>
        {
            b.HasKey(a => a.Id);
            b.Property(a => a.ExternalId).IsRequired();
            b.OwnsOne(a => a.Metadata, m =>
            {
                m.Property(x => x.Title).IsRequired();
                m.Property(x => x.Description);
                m.Property(x => x.Language);
            });

            b.Ignore(a => a.MediaFiles);

            b.OwnsMany<MediaFile>("_mediaFiles", mf =>
            {
                mf.WithOwner().HasForeignKey("AssetId");
                mf.ToTable("MediaFiles");

                mf.HasKey(mf => mf.Id);

                mf.Property(x => x.Id)
                    .HasConversion(v => v.Value, v => new MediaFileId(v))
                    .HasColumnName("MediaFileId")
                    .IsRequired();

                mf.Property(mf => mf.Path).HasConversion(v => v.Value, v => new FilePath(v)).HasColumnName("Path").IsRequired();

                mf.Property(mf => mf.Duration).HasConversion(v => v.Value.TotalSeconds, v => new Duration(TimeSpan.FromMilliseconds(v))).HasColumnName("Duration").IsRequired();
            });

            b.Navigation("_mediaFiles").UsePropertyAccessMode(PropertyAccessMode.Field);

            b.Property<bool>("Archived").HasField("<Archived>k__BackingField");
            b.HasIndex(a => a.ExternalId).IsUnique();
        });

        modelBuilder.Entity<TranscodeJob>(b =>
        {
            b.HasKey(j => j.Id);
            b.Property(j => j.Preset).IsRequired();
            b.Property(j => j.Status);
            b.HasIndex(j => new { j.AssetId, j.Status });
        });

        // Title entity configuration
        modelBuilder.Entity<Title>(entity =>
        {
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Name)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(t => t.Description)
                .HasMaxLength(1000);

            entity.Property(t => t.ReleaseDate)
                .IsRequired();

            // Configure TitleType value object
            entity.Property(t => t.Type)
                .HasConversion(
                    titleType => titleType.Value,
                    value => TitleType.FromString(value))
                .HasMaxLength(50)
                .IsRequired();

            // Unique constraint on Name
            entity.HasIndex(t => t.Name)
                .IsUnique();
        });
    }
}
