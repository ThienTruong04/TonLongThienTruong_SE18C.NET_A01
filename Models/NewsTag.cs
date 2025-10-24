using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TonLongThienTruong_SE18C.NET_A01.Models
{
    [Table("NewsTag")]
    public class NewsTag
    {
  [Key, Column(Order = 0)]
        [StringLength(20)]
        public string NewsArticleID { get; set; } = string.Empty;

        [Key, Column(Order = 1)]
   public int TagID { get; set; }

        [ForeignKey("NewsArticleID")]
        public virtual NewsArticle? NewsArticle { get; set; }

        [ForeignKey("TagID")]
        public virtual Tag? Tag { get; set; }
    }
}
