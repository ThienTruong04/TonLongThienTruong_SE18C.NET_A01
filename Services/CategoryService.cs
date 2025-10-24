using TonLongThienTruong_SE18C.NET_A01.Models;
using TonLongThienTruong_SE18C.NET_A01.Repositories;

namespace TonLongThienTruong_SE18C.NET_A01.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
    {
      _categoryRepository = categoryRepository;
     }

public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
 {
     return await _categoryRepository.GetAllWithDetailsAsync();
}

public async Task<Category?> GetCategoryByIdAsync(short id)
   {
            return await _categoryRepository.GetByIdAsync(id);
        }

  public async Task<IEnumerable<Category>> GetActiveCategoriesAsync()
{
  return await _categoryRepository.GetActiveCategoriesAsync();
   }

     public async Task<IEnumerable<Category>> SearchCategoriesAsync(string? searchTerm, bool? isActive)
        {
  return await _categoryRepository.SearchCategoriesAsync(searchTerm, isActive);
        }

public async Task CreateCategoryAsync(Category category)
 {
       await _categoryRepository.AddAsync(category);
   }

   public async Task UpdateCategoryAsync(Category category)
        {
   await _categoryRepository.UpdateAsync(category);
        }

        public async Task DeleteCategoryAsync(short id)
        {
   var canDelete = await CanDeleteCategoryAsync(id);
            if (!canDelete)
     {
                throw new InvalidOperationException("Cannot delete category that has associated news articles.");
  }
    await _categoryRepository.DeleteAsync(id);
        }

    public async Task<bool> CategoryExistsAsync(short id)
        {
      return await _categoryRepository.ExistsAsync(id);
        }

        public async Task<bool> CanDeleteCategoryAsync(short id)
        {
 return !await _categoryRepository.HasNewsArticlesAsync(id);
    }
    }
}
