using Microsoft.EntityFrameworkCore;
using TonLongThienTruong_SE18C.NET_A01.Data;
using TonLongThienTruong_SE18C.NET_A01.Models;

namespace TonLongThienTruong_SE18C.NET_A01.Repositories
{
    public class NewsArticleRepository : Repository<NewsArticle>, INewsArticleRepository
    {
     private readonly FUNewsManagementDbContext _context;

     public NewsArticleRepository(FUNewsManagementDbContext context) : base(context)
  {
     _context = context;
        }

public async Task<IEnumerable<NewsArticle>> GetAllWithDetailsAsync()
  {
      return await _context.NewsArticles
                .Include(na => na.Category)
        .Include(na => na.CreatedBy)
     .Include(na => na.NewsTags)
          .ThenInclude(nt => nt.Tag)
        .ToListAsync();
        }

        public async Task<NewsArticle?> GetByIdWithDetailsAsync(string id)
      {
 return await _context.NewsArticles
     .Include(na => na.Category)
   .Include(na => na.CreatedBy)
     .Include(na => na.NewsTags)
            .ThenInclude(nt => nt.Tag)
 .FirstOrDefaultAsync(na => na.NewsArticleID == id);
  }

        public async Task<IEnumerable<NewsArticle>> GetActiveNewsArticlesAsync()
        {
      return await _context.NewsArticles
   .Include(na => na.Category)
  .Include(na => na.CreatedBy)
     .Include(na => na.NewsTags)
            .ThenInclude(nt => nt.Tag)
       .Where(na => na.NewsStatus == true)
        .OrderByDescending(na => na.CreatedDate)
    .ToListAsync();
        }

public async Task<IEnumerable<NewsArticle>> SearchNewsArticlesAsync(string? searchTerm, short? categoryId, bool? status)
    {
            var query = _context.NewsArticles
  .Include(na => na.Category)
          .Include(na => na.CreatedBy)
 .Include(na => na.NewsTags)
      .ThenInclude(nt => nt.Tag)
         .AsQueryable();

if (!string.IsNullOrWhiteSpace(searchTerm))
       {
      query = query.Where(na => 
  (na.NewsTitle != null && na.NewsTitle.Contains(searchTerm)) ||
     na.Headline.Contains(searchTerm) ||
     (na.NewsContent != null && na.NewsContent.Contains(searchTerm)));
}

  if (categoryId.HasValue)
  {
    query = query.Where(na => na.CategoryID == categoryId.Value);
    }

  if (status.HasValue)
   {
     query = query.Where(na => na.NewsStatus == status.Value);
 }

      return await query.OrderByDescending(na => na.CreatedDate).ToListAsync();
   }

        public async Task<IEnumerable<NewsArticle>> GetNewsByCreatorAsync(short creatorId)
        {
       return await _context.NewsArticles
    .Include(na => na.Category)
         .Include(na => na.CreatedBy)
         .Include(na => na.NewsTags)
           .ThenInclude(nt => nt.Tag)
  .Where(na => na.CreatedByID == creatorId)
   .OrderByDescending(na => na.CreatedDate)
       .ToListAsync();
}

      public async Task<IEnumerable<NewsArticle>> GetNewsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.NewsArticles
       .Include(na => na.Category)
  .Include(na => na.CreatedBy)
       .Include(na => na.NewsTags)
     .ThenInclude(nt => nt.Tag)
    .Where(na => na.CreatedDate >= startDate && na.CreatedDate <= endDate)
        .OrderByDescending(na => na.CreatedDate)
             .ToListAsync();
 }
    }
}
