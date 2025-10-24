using TonLongThienTruong_SE18C.NET_A01.Models;

namespace TonLongThienTruong_SE18C.NET_A01.Repositories
{
    public interface ITagRepository : IRepository<Tag>
 {
        Task<IEnumerable<Tag>> GetAllTagsAsync();
        Task<IEnumerable<Tag>> GetTagsByNewsArticleIdAsync(string newsArticleId);
    }
}
