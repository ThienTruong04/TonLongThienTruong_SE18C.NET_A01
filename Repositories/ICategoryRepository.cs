using TonLongThienTruong_SE18C.NET_A01.Models;

namespace TonLongThienTruong_SE18C.NET_A01.Repositories
{
    public interface ICategoryRepository : IRepository<Category>
{
        Task<IEnumerable<Category>> GetAllWithDetailsAsync();
        Task<IEnumerable<Category>> GetActiveCategoriesAsync();
      Task<bool> HasNewsArticlesAsync(short categoryId);
        Task<IEnumerable<Category>> SearchCategoriesAsync(string? searchTerm, bool? isActive);
    }
}
