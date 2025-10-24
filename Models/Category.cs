using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TonLongThienTruong_SE18C.NET_A01.Models
{
    [Table("Category")]
public class Category
    {
[Key]
     [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
 public short CategoryID { get; set; }

        [Required]
        [StringLength(100)]
      public string CategoryName { get; set; } = string.Empty;

        [Required]
   [StringLength(250)]
    public string CategoryDesciption { get; set; } = string.Empty;

        public short? ParentCategoryID { get; set; }

    public bool? IsActive { get; set; }

        [ForeignKey("ParentCategoryID")]
    public virtual Category? ParentCategory { get; set; }

        public virtual ICollection<Category> ChildCategories { get; set; } = new List<Category>();
        public virtual ICollection<NewsArticle> NewsArticles { get; set; } = new List<NewsArticle>();
    }
}
