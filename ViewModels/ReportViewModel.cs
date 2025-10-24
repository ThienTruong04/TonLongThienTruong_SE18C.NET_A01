namespace TonLongThienTruong_SE18C.NET_A01.ViewModels
{
    public class ReportViewModel
    {
 public DateTime StartDate { get; set; } = DateTime.Now.AddMonths(-1);
   public DateTime EndDate { get; set; } = DateTime.Now;
        public IEnumerable<Models.NewsArticle> NewsArticles { get; set; } = new List<Models.NewsArticle>();
    }
}
