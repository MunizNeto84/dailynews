using DailyNews.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyNews.Infrastructure.Persistence.Configurations;

public class ArticleLevelConfiguration: IEntityTypeConfiguration<ArticleLevel>
{
    public void Configure(EntityTypeBuilder<ArticleLevel> builder)
    {
        builder.ToTable("article_levels");
        builder.HasKey(al => al.Id);
        builder.Property(al => al.Id)
            .HasColumnName("id");

        //Properties

        builder.Property(al => al.ArticleId)
            .HasColumnName("article_id")
            .IsRequired();    

        builder.Property(al => al.Level)
            .HasColumnName("level")
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(al => al.Title)
            .HasColumnName("title")
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(al => al.Content)
            .HasColumnName("content")
            .IsRequired();

        builder.Property(al => al.KeyVocabulary)
            .HasColumnName("key_vocabulary")
            .HasColumnType("jsonb");

        builder.Property(al => al.AudioPath)
            .HasColumnName("audio_path")
            .HasMaxLength(500);

        builder.Property(al => al.AudioDurationSeconds)
            .HasColumnName("audio_duration_seconds");     
        
        builder.Property(al => al.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        //Index
        builder.HasIndex(al => new
        {
            al.ArticleId, al.Level
        }).IsUnique();

        //
        builder.HasOne(al => al.Article)
            .WithMany(a => a.Levels)
            .HasForeignKey(al => al.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);                           
    }
}