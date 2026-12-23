using DailyNews.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyNews.Infrastructure.Persistence.Configurations;

public class ArticleConfiguration: IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> builder)
    {
        builder.ToTable("articles");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id)
            .HasColumnName("id");

        //Properties

        builder.Property(a => a.SourceId)
            .HasColumnName("source_id")
            .IsRequired();

        builder.Property(a => a.OriginalTitle)
            .HasColumnName("original_title")
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(a => a.OriginalUrl)
            .HasColumnName("original_url")
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(a => a.OriginalContent)
            .HasColumnName("original_content")
            .IsRequired();

        builder.Property(a => a.OriginalLanguage)
            .HasColumnName("original_language")
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(a => a.PublishedAt)
            .HasColumnName("published_at")
            .IsRequired();

        builder.Property(a => a.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(30);
        
        builder.Property(a => a.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(a => a.UpdatedAt)
            .HasColumnName("updated_at");   

        //Index
        builder.HasIndex(a => a.OriginalUrl)
            .IsUnique();

        builder.HasIndex(a => a.Status); 

        builder.HasOne(a => a.Source)
            .WithMany(s => s.Articles)
            .HasForeignKey(a => a.SourceId)
                .OnDelete(DeleteBehavior.Restrict);                           
    }
}