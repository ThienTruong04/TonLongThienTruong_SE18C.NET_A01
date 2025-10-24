using TonLongThienTruong_SE18C.NET_A01.Models;

namespace TonLongThienTruong_SE18C.NET_A01.ViewModels
{
    public class NewsArticleViewModel
{
 public NewsArticle? NewsArticle { get; set; }
        public List<int> SelectedTagIds { get; set; } = new List<int>();
     public IEnumerable<Tag> AvailableTags { get; set; } = new List<Tag>();
     public IEnumerable<Category> AvailableCategories { get; set; } = new List<Category>();
    }
}
