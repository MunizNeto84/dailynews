using DailyNews.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyNews.Infrastructure.Persistence.Configurations;

public class ArticleImageConfiguration: IEntityTypeConfiguration<ArticleImage>
{
    public void Configure(EntityTypeBuilder<ArticleImage> builder)
    {
        builder.ToTable("article_images");
        builder.HasKey(ai => ai.Id);
        builder.Property(ai => ai.Id)
            .HasColumnName("id");

        //Properties    
        builder.Property(ai => ai.Id)
            .HasColumnName("id");

        builder.Property(ai => ai.ArticleId)
            .HasColumnName("article_id")
            .IsRequired();

        builder.Property(ai => ai.PromptUsed)
            .HasColumnName("prompt_used")
            .IsRequired();

        builder.Property(ai => ai.ImagePath)
            .HasColumnName("image_path")
            .IsRequired()
            .HasMaxLength(500);
        
        builder.Property(ai => ai.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        //Index
        builder.HasIndex(ai => ai.ArticleId)
        .IsUnique();

        //
        builder.HasOne(ai => ai.Article)
            .WithOne(a => a.Image)
            .HasForeignKey<ArticleImage>(ai => ai.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);                           
    }
}