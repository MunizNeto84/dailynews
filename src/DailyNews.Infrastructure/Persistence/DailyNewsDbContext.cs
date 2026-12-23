using DailyNews.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DailyNews.Infrastructure.Persistence;

public class DailyNewsDbContext : DbContext
{
    public DailyNewsDbContext
    (
        DbContextOptions<DailyNewsDbContext> options
    )
    : base(options) {}

    public DbSet<Source> Sources {get; set;}
    public DbSet<Article> Articles {get; set;}
    public DbSet<ArticleLevel> ArticleLevels {get; set;}
    public DbSet<ArticleImage> ArticleImages {get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly
        (
            typeof(DailyNewsDbContext).Assembly 
        );
    }
}