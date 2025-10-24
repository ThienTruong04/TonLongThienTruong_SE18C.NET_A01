using Microsoft.AspNetCore.Mvc;
using TonLongThienTruong_SE18C.NET_A01.Helpers;
using TonLongThienTruong_SE18C.NET_A01.Models;
using TonLongThienTruong_SE18C.NET_A01.Services;

namespace TonLongThienTruong_SE18C.NET_A01.Controllers
{
    public class CategoriesController : Controller
    {
   private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
       _categoryService = categoryService;
}

        private bool IsStaff()
        {
   var role = HttpContext.Session.GetInt32(SessionHelper.SessionKeyUserRole);
            return role == 1;
        }

  // GET: Categories
        public async Task<IActionResult> Index(string? searchTerm, bool? isActive)
      {
   if (!IsStaff())
            {
     return RedirectToAction("Login", "Account");
            }

 ViewBag.SearchTerm = searchTerm;
          ViewBag.IsActive = isActive;

            IEnumerable<Category> categories;

  if (!string.IsNullOrWhiteSpace(searchTerm) || isActive.HasValue)
     {
       categories = await _categoryService.SearchCategoriesAsync(searchTerm, isActive);
            }
            else
     {
      categories = await _categoryService.GetAllCategoriesAsync();
            }

         return View(categories);
   }

        // GET: Categories/Details/5
        public async Task<IActionResult> Details(short id)
        {
   if (!IsStaff())
            {
             return RedirectToAction("Login", "Account");
    }

      var category = await _categoryService.GetCategoryByIdAsync(id);
 if (category == null)
         {
return NotFound();
     }

     return View(category);
        }

        // GET: Categories/Create
        public async Task<IActionResult> Create()
      {
        if (!IsStaff())
            {
           return RedirectToAction("Login", "Account");
  }

ViewBag.ParentCategories = await _categoryService.GetActiveCategoriesAsync();
      return View();
        }

 // POST: Categories/Create
    [HttpPost]
        [ValidateAntiForgeryToken]
   public async Task<IActionResult> Create(Category category)
  {
            if (!IsStaff())
          {
                return RedirectToAction("Login", "Account");
  }

       if (ModelState.IsValid)
    {
        try
   {
              await _categoryService.CreateCategoryAsync(category);
          TempData["SuccessMessage"] = "Category created successfully";
      return RedirectToAction(nameof(Index));
     }
     catch (Exception ex)
       {
        ModelState.AddModelError("", $"Error creating category: {ex.Message}");
          }
          }

   ViewBag.ParentCategories = await _categoryService.GetActiveCategoriesAsync();
  return View(category);
        }

        // GET: Categories/Edit/5
    public async Task<IActionResult> Edit(short id)
        {
      if (!IsStaff())
            {
       return RedirectToAction("Login", "Account");
            }

        var category = await _categoryService.GetCategoryByIdAsync(id);
 if (category == null)
            {
    return NotFound();
   }

            ViewBag.ParentCategories = await _categoryService.GetActiveCategoriesAsync();
            return View(category);
     }

        // POST: Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, Category category)
        {
        if (!IsStaff())
       {
     return RedirectToAction("Login", "Account");
     }

  if (id != category.CategoryID)
  {
       return NotFound();
     }

            if (ModelState.IsValid)
         {
  try
        {
await _categoryService.UpdateCategoryAsync(category);
    TempData["SuccessMessage"] = "Category updated successfully";
        return RedirectToAction(nameof(Index));
   }
      catch (Exception ex)
       {
   ModelState.AddModelError("", $"Error updating category: {ex.Message}");
      }
      }

    ViewBag.ParentCategories = await _categoryService.GetActiveCategoriesAsync();
            return View(category);
        }

        // GET: Categories/Delete/5
      public async Task<IActionResult> Delete(short id)
        {
if (!IsStaff())
            {
     return RedirectToAction("Login", "Account");
  }

            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
            {
       return NotFound();
        }

            var canDelete = await _categoryService.CanDeleteCategoryAsync(id);
    ViewBag.CanDelete = canDelete;

   return View(category);
        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("Delete")]
     [ValidateAntiForgeryToken]
     public async Task<IActionResult> DeleteConfirmed(short id)
      {
            if (!IsStaff())
            {
  return RedirectToAction("Login", "Account");
            }

   try
  {
        await _categoryService.DeleteCategoryAsync(id);
           TempData["SuccessMessage"] = "Category deleted successfully";
   }
     catch (InvalidOperationException ex)
            {
TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
        TempData["ErrorMessage"] = $"Error deleting category: {ex.Message}";
  }

    return RedirectToAction(nameof(Index));
 }
    }
}
