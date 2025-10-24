using TonLongThienTruong_SE18C.NET_A01.Models;

namespace TonLongThienTruong_SE18C.NET_A01.Repositories
{
  public interface INewsTagRepository
    {
        Task AddNewsTagAsync(NewsTag newsTag);
Task RemoveNewsTagsAsync(string newsArticleId);
     Task<IEnumerable<NewsTag>> GetByNewsArticleIdAsync(string newsArticleId);
    }
}
