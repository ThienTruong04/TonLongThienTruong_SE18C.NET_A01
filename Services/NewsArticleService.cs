using TonLongThienTruong_SE18C.NET_A01.Models;
using TonLongThienTruong_SE18C.NET_A01.Repositories;

namespace TonLongThienTruong_SE18C.NET_A01.Services
{
  public class NewsArticleService : INewsArticleService
    {
   private readonly INewsArticleRepository _newsArticleRepository;
        private readonly INewsTagRepository _newsTagRepository;

    public NewsArticleService(INewsArticleRepository newsArticleRepository, INewsTagRepository newsTagRepository)
   {
   _newsArticleRepository = newsArticleRepository;
       _newsTagRepository = newsTagRepository;
        }

        public async Task<IEnumerable<NewsArticle>> GetAllNewsArticlesAsync()
     {
  return await _newsArticleRepository.GetAllWithDetailsAsync();
    }

public async Task<NewsArticle?> GetNewsArticleByIdAsync(string id)
{
       return await _newsArticleRepository.GetByIdWithDetailsAsync(id);
 }

        public async Task<IEnumerable<NewsArticle>> GetActiveNewsArticlesAsync()
   {
  return await _newsArticleRepository.GetActiveNewsArticlesAsync();
   }

        public async Task<IEnumerable<NewsArticle>> SearchNewsArticlesAsync(string? searchTerm, short? categoryId, bool? status)
      {
  return await _newsArticleRepository.SearchNewsArticlesAsync(searchTerm, categoryId, status);
      }

   public async Task<IEnumerable<NewsArticle>> GetNewsByCreatorAsync(short creatorId)
        {
            return await _newsArticleRepository.GetNewsByCreatorAsync(creatorId);
     }

    public async Task<IEnumerable<NewsArticle>> GetNewsByDateRangeAsync(DateTime startDate, DateTime endDate)
     {
        return await _newsArticleRepository.GetNewsByDateRangeAsync(startDate, endDate);
        }

     public async Task CreateNewsArticleAsync(NewsArticle newsArticle, List<int> tagIds)
        {
    await _newsArticleRepository.AddAsync(newsArticle);

     foreach (var tagId in tagIds)
       {
                await _newsTagRepository.AddNewsTagAsync(new NewsTag
    {
      NewsArticleID = newsArticle.NewsArticleID,
     TagID = tagId
            });
}
        }

public async Task UpdateNewsArticleAsync(NewsArticle newsArticle, List<int> tagIds)
        {
            await _newsArticleRepository.UpdateAsync(newsArticle);

   // Remove existing tags
     await _newsTagRepository.RemoveNewsTagsAsync(newsArticle.NewsArticleID);

   // Add new tags
  foreach (var tagId in tagIds)
 {
    await _newsTagRepository.AddNewsTagAsync(new NewsTag
         {
    NewsArticleID = newsArticle.NewsArticleID,
TagID = tagId
     });
       }
        }

        public async Task DeleteNewsArticleAsync(string id)
        {
            await _newsArticleRepository.DeleteAsync(id);
        }

        public async Task<bool> NewsArticleExistsAsync(string id)
        {
     return await _newsArticleRepository.ExistsAsync(id);
    }
    }
}
