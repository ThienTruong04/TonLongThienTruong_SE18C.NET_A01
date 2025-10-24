using TonLongThienTruong_SE18C.NET_A01.Models;

namespace TonLongThienTruong_SE18C.NET_A01.Services
{
    public interface INewsArticleService
    {
        Task<IEnumerable<NewsArticle>> GetAllNewsArticlesAsync();
     Task<NewsArticle?> GetNewsArticleByIdAsync(string id);
        Task<IEnumerable<NewsArticle>> GetActiveNewsArticlesAsync();
        Task<IEnumerable<NewsArticle>> SearchNewsArticlesAsync(string? searchTerm, short? categoryId, bool? status);
        Task<IEnumerable<NewsArticle>> GetNewsByCreatorAsync(short creatorId);
        Task<IEnumerable<NewsArticle>> GetNewsByDateRangeAsync(DateTime startDate, DateTime endDate);
     Task CreateNewsArticleAsync(NewsArticle newsArticle, List<int> tagIds);
        Task UpdateNewsArticleAsync(NewsArticle newsArticle, List<int> tagIds);
Task DeleteNewsArticleAsync(string id);
        Task<bool> NewsArticleExistsAsync(string id);
    }
}
