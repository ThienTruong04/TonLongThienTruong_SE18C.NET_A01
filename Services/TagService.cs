using TonLongThienTruong_SE18C.NET_A01.Models;
using TonLongThienTruong_SE18C.NET_A01.Repositories;

namespace TonLongThienTruong_SE18C.NET_A01.Services
{
    public class TagService : ITagService
    {
     private readonly ITagRepository _tagRepository;

  public TagService(ITagRepository tagRepository)
     {
   _tagRepository = tagRepository;
  }

public async Task<IEnumerable<Tag>> GetAllTagsAsync()
  {
       return await _tagRepository.GetAllTagsAsync();
 }

        public async Task<Tag?> GetTagByIdAsync(int id)
   {
      return await _tagRepository.GetByIdAsync(id);
        }

     public async Task<IEnumerable<Tag>> GetTagsByNewsArticleIdAsync(string newsArticleId)
   {
    return await _tagRepository.GetTagsByNewsArticleIdAsync(newsArticleId);
        }
    }
}
