using DailyNews.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyNews.Infrastructure.Persistence.Configurations;

public class SourceConfiguration: IEntityTypeConfiguration<Source>
{
    public void Configure(EntityTypeBuilder<Source> builder)
    {
        builder.ToTable("sources");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id)
            .HasColumnName("id");

        //Properties

        builder.Property(s => s.Name)
            .HasColumnName("name")
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(s => s.Url)
            .HasColumnName("url")
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(s => s.FeedUrl)
            .HasColumnName("feed_url")
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(s => s.Category)
            .HasColumnName("category")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.Language)
            .HasColumnName("language")
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(s => s.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.Property(s => s.LastFetchedAt)
            .HasColumnName("last_fetched_at");
        
        builder.Property(s => s.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.HasIndex(s => s.FeedUrl)
            .IsUnique();                      
    }
}