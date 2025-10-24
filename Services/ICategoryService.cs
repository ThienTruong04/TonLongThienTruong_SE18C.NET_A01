using TonLongThienTruong_SE18C.NET_A01.Models;

namespace TonLongThienTruong_SE18C.NET_A01.Services
{
    public interface ICategoryService
    {
 Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<Category?> GetCategoryByIdAsync(short id);
        Task<IEnumerable<Category>> GetActiveCategoriesAsync();
  Task<IEnumerable<Category>> SearchCategoriesAsync(string? searchTerm, bool? isActive);
        Task CreateCategoryAsync(Category category);
        Task UpdateCategoryAsync(Category category);
      Task DeleteCategoryAsync(short id);
Task<bool> CategoryExistsAsync(short id);
   Task<bool> CanDeleteCategoryAsync(short id);
    }
}
