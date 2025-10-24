using Microsoft.EntityFrameworkCore;
using TonLongThienTruong_SE18C.NET_A01.Data;
using TonLongThienTruong_SE18C.NET_A01.Models;

namespace TonLongThienTruong_SE18C.NET_A01.Repositories
{
    public class TagRepository : Repository<Tag>, ITagRepository
    {
        private readonly FUNewsManagementDbContext _context;

        public TagRepository(FUNewsManagementDbContext context) : base(context)
 {
     _context = context;
        }

        public async Task<IEnumerable<Tag>> GetAllTagsAsync()
        {
       return await _context.Tags.ToListAsync();
    }

  public async Task<IEnumerable<Tag>> GetTagsByNewsArticleIdAsync(string newsArticleId)
        {
       return await _context.NewsTags
    .Where(nt => nt.NewsArticleID == newsArticleId)
  .Select(nt => nt.Tag!)
                .ToListAsync();
        }
    }
}
