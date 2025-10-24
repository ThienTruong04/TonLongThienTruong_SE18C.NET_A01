using Microsoft.AspNetCore.Mvc;
using TonLongThienTruong_SE18C.NET_A01.Helpers;
using TonLongThienTruong_SE18C.NET_A01.Models;
using TonLongThienTruong_SE18C.NET_A01.Services;
using TonLongThienTruong_SE18C.NET_A01.ViewModels;

namespace TonLongThienTruong_SE18C.NET_A01.Controllers
{
    public class NewsArticlesController : Controller
 {
        private readonly INewsArticleService _newsArticleService;
        private readonly ICategoryService _categoryService;
        private readonly ITagService _tagService;

        public NewsArticlesController(INewsArticleService newsArticleService, ICategoryService categoryService, ITagService tagService)
        {
     _newsArticleService = newsArticleService;
     _categoryService = categoryService;
            _tagService = tagService;
        }

        private bool IsStaff()
      {
          var role = HttpContext.Session.GetInt32(SessionHelper.SessionKeyUserRole);
 return role == 1;
  }

   private short? GetCurrentUserId()
        {
            var userIdString = HttpContext.Session.GetString(SessionHelper.SessionKeyUserId);
   if (string.IsNullOrEmpty(userIdString))
                return null;
            return short.Parse(userIdString);
     }

        // GET: NewsArticles
        public async Task<IActionResult> Index(string? searchTerm, short? categoryId, bool? status)
        {
      if (!IsStaff())
      {
          return RedirectToAction("Login", "Account");
        }

     ViewBag.Categories = await _categoryService.GetActiveCategoriesAsync();
       ViewBag.SearchTerm = searchTerm;
            ViewBag.CategoryId = categoryId;
        ViewBag.Status = status;

      IEnumerable<NewsArticle> newsArticles;

   if (!string.IsNullOrWhiteSpace(searchTerm) || categoryId.HasValue || status.HasValue)
       {
           newsArticles = await _newsArticleService.SearchNewsArticlesAsync(searchTerm, categoryId, status);
     }
      else
 {
          newsArticles = await _newsArticleService.GetAllNewsArticlesAsync();
   }

    return View(newsArticles);
 }

        // GET: NewsArticles/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (!IsStaff())
        {
            return RedirectToAction("Login", "Account");
            }

        if (string.IsNullOrEmpty(id))
            {
           return NotFound();
            }

 var newsArticle = await _newsArticleService.GetNewsArticleByIdAsync(id);
         if (newsArticle == null)
{
    return NotFound();
   }

return View(newsArticle);
 }

        // GET: NewsArticles/Create
   public async Task<IActionResult> Create()
        {
            if (!IsStaff())
     {
          return RedirectToAction("Login", "Account");
  }

       var viewModel = new NewsArticleViewModel
       {
      AvailableCategories = await _categoryService.GetActiveCategoriesAsync(),
        AvailableTags = await _tagService.GetAllTagsAsync()
    };

        return View(viewModel);
        }

        // POST: NewsArticles/Create
        [HttpPost]
   [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NewsArticleViewModel viewModel)
        {
    if (!IsStaff())
        {
       return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid && viewModel.NewsArticle != null)
       {
     try
 {
        var userId = GetCurrentUserId();
      if (!userId.HasValue)
            {
        return RedirectToAction("Login", "Account");
          }

        viewModel.NewsArticle.CreatedByID = userId.Value;
             viewModel.NewsArticle.UpdatedByID = userId.Value;
         viewModel.NewsArticle.CreatedDate = DateTime.Now;
   viewModel.NewsArticle.ModifiedDate = DateTime.Now;

              await _newsArticleService.CreateNewsArticleAsync(viewModel.NewsArticle, viewModel.SelectedTagIds);
         TempData["SuccessMessage"] = "News article created successfully";
     return RedirectToAction(nameof(Index));
     }
catch (Exception ex)
      {
          ModelState.AddModelError("", $"Error creating news article: {ex.Message}");
         }
     }

   viewModel.AvailableCategories = await _categoryService.GetActiveCategoriesAsync();
viewModel.AvailableTags = await _tagService.GetAllTagsAsync();
     return View(viewModel);
 }

        // GET: NewsArticles/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
  if (!IsStaff())
{
   return RedirectToAction("Login", "Account");
     }

            if (string.IsNullOrEmpty(id))
            {
     return NotFound();
 }

  var newsArticle = await _newsArticleService.GetNewsArticleByIdAsync(id);
   if (newsArticle == null)
          {
 return NotFound();
        }

  var viewModel = new NewsArticleViewModel
            {
    NewsArticle = newsArticle,
                SelectedTagIds = newsArticle.NewsTags.Select(nt => nt.TagID).ToList(),
     AvailableCategories = await _categoryService.GetActiveCategoriesAsync(),
  AvailableTags = await _tagService.GetAllTagsAsync()
      };

            return View(viewModel);
        }

      // POST: NewsArticles/Edit/5
        [HttpPost]
  [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, NewsArticleViewModel viewModel)
        {
     if (!IsStaff())
            {
        return RedirectToAction("Login", "Account");
            }

  if (id != viewModel.NewsArticle?.NewsArticleID)
            {
     return NotFound();
  }

    if (ModelState.IsValid && viewModel.NewsArticle != null)
   {
     try
      {
      var userId = GetCurrentUserId();
              if (!userId.HasValue)
                    {
            return RedirectToAction("Login", "Account");
           }

          viewModel.NewsArticle.UpdatedByID = userId.Value;
             viewModel.NewsArticle.ModifiedDate = DateTime.Now;

 await _newsArticleService.UpdateNewsArticleAsync(viewModel.NewsArticle, viewModel.SelectedTagIds);
             TempData["SuccessMessage"] = "News article updated successfully";
          return RedirectToAction(nameof(Index));
           }
    catch (Exception ex)
       {
         ModelState.AddModelError("", $"Error updating news article: {ex.Message}");
            }
         }

  viewModel.AvailableCategories = await _categoryService.GetActiveCategoriesAsync();
    viewModel.AvailableTags = await _tagService.GetAllTagsAsync();
return View(viewModel);
     }

      // GET: NewsArticles/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
if (!IsStaff())
      {
                return RedirectToAction("Login", "Account");
  }

 if (string.IsNullOrEmpty(id))
  {
     return NotFound();
        }

       var newsArticle = await _newsArticleService.GetNewsArticleByIdAsync(id);
        if (newsArticle == null)
            {
     return NotFound();
          }

       return View(newsArticle);
        }

        // POST: NewsArticles/Delete/5
 [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            if (!IsStaff())
 {
      return RedirectToAction("Login", "Account");
    }

   try
 {
          await _newsArticleService.DeleteNewsArticleAsync(id);
                TempData["SuccessMessage"] = "News article deleted successfully";
            }
  catch (Exception ex)
          {
            TempData["ErrorMessage"] = $"Error deleting news article: {ex.Message}";
  }

            return RedirectToAction(nameof(Index));
        }

 // GET: NewsArticles/MyNews
        public async Task<IActionResult> MyNews()
    {
        if (!IsStaff())
     {
          return RedirectToAction("Login", "Account");
     }

            var userId = GetCurrentUserId();
            if (!userId.HasValue)
          {
                return RedirectToAction("Login", "Account");
       }

  var newsArticles = await _newsArticleService.GetNewsByCreatorAsync(userId.Value);
    return View(newsArticles);
        }
    }
}
