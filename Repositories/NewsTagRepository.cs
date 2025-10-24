using Microsoft.EntityFrameworkCore;
using TonLongThienTruong_SE18C.NET_A01.Data;
using TonLongThienTruong_SE18C.NET_A01.Models;

namespace TonLongThienTruong_SE18C.NET_A01.Repositories
{
    public class NewsTagRepository : INewsTagRepository
    {
        private readonly FUNewsManagementDbContext _context;

   public NewsTagRepository(FUNewsManagementDbContext context)
        {
            _context = context;
        }

        public async Task AddNewsTagAsync(NewsTag newsTag)
 {
            await _context.NewsTags.AddAsync(newsTag);
     await _context.SaveChangesAsync();
        }

        public async Task RemoveNewsTagsAsync(string newsArticleId)
        {
         var newsTags = await _context.NewsTags
         .Where(nt => nt.NewsArticleID == newsArticleId)
       .ToListAsync();
         
            _context.NewsTags.RemoveRange(newsTags);
       await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<NewsTag>> GetByNewsArticleIdAsync(string newsArticleId)
        {
   return await _context.NewsTags
.Include(nt => nt.Tag)
         .Where(nt => nt.NewsArticleID == newsArticleId)
         .ToListAsync();
        }
    }
}
