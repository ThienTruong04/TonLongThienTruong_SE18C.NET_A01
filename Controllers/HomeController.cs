using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TonLongThienTruong_SE18C.NET_A01.Models;
using TonLongThienTruong_SE18C.NET_A01.Services;

namespace TonLongThienTruong_SE18C.NET_A01.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly INewsArticleService _newsArticleService;
        private readonly ICategoryService _categoryService;

        public HomeController(ILogger<HomeController> logger, INewsArticleService newsArticleService, ICategoryService categoryService)
        {
            _logger = logger;
            _newsArticleService = newsArticleService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(string? searchTerm, short? categoryId)
        {
            ViewBag.Categories = await _categoryService.GetActiveCategoriesAsync();
            ViewBag.SearchTerm = searchTerm;
            ViewBag.CategoryId = categoryId;

            IEnumerable<NewsArticle> newsArticles;

            if (!string.IsNullOrWhiteSpace(searchTerm) || categoryId.HasValue)
            {
                newsArticles = await _newsArticleService.SearchNewsArticlesAsync(searchTerm, categoryId, true);
            }
            else
            {
                newsArticles = await _newsArticleService.GetActiveNewsArticlesAsync();
            }

            return View(newsArticles);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var newsArticle = await _newsArticleService.GetNewsArticleByIdAsync(id);

            if (newsArticle == null || newsArticle.NewsStatus != true)
            {
                return NotFound();
            }

            return View(newsArticle);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
