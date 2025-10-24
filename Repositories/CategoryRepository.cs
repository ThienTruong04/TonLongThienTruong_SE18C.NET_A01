using Microsoft.EntityFrameworkCore;
using TonLongThienTruong_SE18C.NET_A01.Data;
using TonLongThienTruong_SE18C.NET_A01.Models;

namespace TonLongThienTruong_SE18C.NET_A01.Repositories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        private readonly FUNewsManagementDbContext _context;

        public CategoryRepository(FUNewsManagementDbContext context) : base(context)
        {
 _context = context;
  }

public async Task<IEnumerable<Category>> GetAllWithDetailsAsync()
{
    return await _context.Categories
  .Include(c => c.ParentCategory)
     .ToListAsync();
    }

  public async Task<IEnumerable<Category>> GetActiveCategoriesAsync()
 {
     return await _context.Categories
         .Where(c => c.IsActive == true)
  .ToListAsync();
 }

 public async Task<bool> HasNewsArticlesAsync(short categoryId)
        {
      return await _context.NewsArticles
  .AnyAsync(na => na.CategoryID == categoryId);
   }

        public async Task<IEnumerable<Category>> SearchCategoriesAsync(string? searchTerm, bool? isActive)
        {
  var query = _context.Categories
     .Include(c => c.ParentCategory)
    .AsQueryable();

     if (!string.IsNullOrWhiteSpace(searchTerm))
 {
        query = query.Where(c => 
         c.CategoryName.Contains(searchTerm) ||
     c.CategoryDesciption.Contains(searchTerm));
   }

            if (isActive.HasValue)
   {
   query = query.Where(c => c.IsActive == isActive.Value);
       }

  return await query.ToListAsync();
    }
    }
}
