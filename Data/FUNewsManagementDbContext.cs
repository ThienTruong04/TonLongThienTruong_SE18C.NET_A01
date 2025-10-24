using Microsoft.EntityFrameworkCore;
using TonLongThienTruong_SE18C.NET_A01.Models;

namespace TonLongThienTruong_SE18C.NET_A01.Data
{
    public class FUNewsManagementDbContext : DbContext
    {
      public FUNewsManagementDbContext(DbContextOptions<FUNewsManagementDbContext> options)
      : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<SystemAccount> SystemAccounts { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<NewsArticle> NewsArticles { get; set; }
        public DbSet<NewsTag> NewsTags { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

          // Configure composite key for NewsTag
      modelBuilder.Entity<NewsTag>()
  .HasKey(nt => new { nt.NewsArticleID, nt.TagID });

       // Configure Category self-referencing relationship
     modelBuilder.Entity<Category>()
            .HasOne(c => c.ParentCategory)
      .WithMany(c => c.ChildCategories)
                .HasForeignKey(c => c.ParentCategoryID)
              .OnDelete(DeleteBehavior.Restrict);

     // Configure NewsArticle relationships
            modelBuilder.Entity<NewsArticle>()
    .HasOne(na => na.Category)
       .WithMany(c => c.NewsArticles)
  .HasForeignKey(na => na.CategoryID)
              .OnDelete(DeleteBehavior.Cascade);

      modelBuilder.Entity<NewsArticle>()
 .HasOne(na => na.CreatedBy)
.WithMany(sa => sa.CreatedNewsArticles)
          .HasForeignKey(na => na.CreatedByID)
     .OnDelete(DeleteBehavior.Cascade);

        // Configure NewsTag relationships
          modelBuilder.Entity<NewsTag>()
        .HasOne(nt => nt.NewsArticle)
    .WithMany(na => na.NewsTags)
            .HasForeignKey(nt => nt.NewsArticleID)
  .OnDelete(DeleteBehavior.Cascade);

       modelBuilder.Entity<NewsTag>()
         .HasOne(nt => nt.Tag)
     .WithMany(t => t.NewsTags)
       .HasForeignKey(nt => nt.TagID)
       .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
