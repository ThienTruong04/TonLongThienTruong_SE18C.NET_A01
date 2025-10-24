using Microsoft.AspNetCore.Mvc;
using TonLongThienTruong_SE18C.NET_A01.Helpers;
using TonLongThienTruong_SE18C.NET_A01.Models;
using TonLongThienTruong_SE18C.NET_A01.Services;
using TonLongThienTruong_SE18C.NET_A01.ViewModels;

namespace TonLongThienTruong_SE18C.NET_A01.Controllers
{
    public class SystemAccountsController : Controller
    {
  private readonly ISystemAccountService _accountService;
  private readonly INewsArticleService _newsArticleService;

public SystemAccountsController(ISystemAccountService accountService, INewsArticleService newsArticleService)
 {
       _accountService = accountService;
_newsArticleService = newsArticleService;
        }

        private bool IsAdmin()
        {
 var role = HttpContext.Session.GetInt32(SessionHelper.SessionKeyUserRole);
  return role == 0;
        }

        // GET: SystemAccounts
        public async Task<IActionResult> Index(string? searchTerm, int? role)
 {
   if (!IsAdmin())
   {
     return RedirectToAction("Login", "Account");
   }

       ViewBag.SearchTerm = searchTerm;
      ViewBag.Role = role;

      IEnumerable<SystemAccount> accounts;

     if (!string.IsNullOrWhiteSpace(searchTerm) || role.HasValue)
      {
         accounts = await _accountService.SearchAccountsAsync(searchTerm, role);
  }
   else
  {
       accounts = await _accountService.GetAllAccountsAsync();
        }

   return View(accounts);
        }

      // GET: SystemAccounts/Details/5
     public async Task<IActionResult> Details(short id)
        {
   if (!IsAdmin())
   {
 return RedirectToAction("Login", "Account");
            }

   var account = await _accountService.GetAccountByIdAsync(id);
        if (account == null)
            {
      return NotFound();
            }

            return View(account);
   }

    // GET: SystemAccounts/Create
        public IActionResult Create()
        {
    if (!IsAdmin())
 {
return RedirectToAction("Login", "Account");
       }

   return View();
        }

        // POST: SystemAccounts/Create
   [HttpPost]
        [ValidateAntiForgeryToken]
   public async Task<IActionResult> Create(SystemAccount account)
    {
      if (!IsAdmin())
          {
         return RedirectToAction("Login", "Account");
        }

            if (ModelState.IsValid)
       {
       try
   {
  await _accountService.CreateAccountAsync(account);
           TempData["SuccessMessage"] = "Account created successfully";
     return RedirectToAction(nameof(Index));
       }
            catch (Exception ex)
   {
       ModelState.AddModelError("", $"Error creating account: {ex.Message}");
            }
            }

     return View(account);
    }

 // GET: SystemAccounts/Edit/5
        public async Task<IActionResult> Edit(short id)
        {
 if (!IsAdmin())
   {
      return RedirectToAction("Login", "Account");
            }

     var account = await _accountService.GetAccountByIdAsync(id);
   if (account == null)
   {
    return NotFound();
      }

  return View(account);
   }

   // POST: SystemAccounts/Edit/5
     [HttpPost]
     [ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(short id, SystemAccount account)
    {
            if (!IsAdmin())
      {
     return RedirectToAction("Login", "Account");
       }

if (id != account.AccountID)
 {
       return NotFound();
  }

   if (ModelState.IsValid)
       {
      try
       {
         await _accountService.UpdateAccountAsync(account);
       TempData["SuccessMessage"] = "Account updated successfully";
     return RedirectToAction(nameof(Index));
         }
        catch (Exception ex)
   {
      ModelState.AddModelError("", $"Error updating account: {ex.Message}");
            }
   }

         return View(account);
   }

        // GET: SystemAccounts/Delete/5
      public async Task<IActionResult> Delete(short id)
   {
if (!IsAdmin())
       {
        return RedirectToAction("Login", "Account");
   }

  var account = await _accountService.GetAccountByIdAsync(id);
if (account == null)
       {
      return NotFound();
            }

          return View(account);
        }

        // POST: SystemAccounts/Delete/5
  [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
   public async Task<IActionResult> DeleteConfirmed(short id)
    {
   if (!IsAdmin())
            {
 return RedirectToAction("Login", "Account");
    }

try
  {
   await _accountService.DeleteAccountAsync(id);
       TempData["SuccessMessage"] = "Account deleted successfully";
            }
    catch (Exception ex)
   {
   TempData["ErrorMessage"] = $"Error deleting account: {ex.Message}";
      }

          return RedirectToAction(nameof(Index));
        }

        // GET: SystemAccounts/Report
 public IActionResult Report()
        {
    if (!IsAdmin())
   {
   return RedirectToAction("Login", "Account");
 }

      var viewModel = new ReportViewModel
       {
           StartDate = DateTime.Now.AddMonths(-1),
    EndDate = DateTime.Now
            };

            return View(viewModel);
     }

        // POST: SystemAccounts/Report
  [HttpPost]
      [ValidateAntiForgeryToken]
  public async Task<IActionResult> Report(ReportViewModel viewModel)
    {
    if (!IsAdmin())
  {
     return RedirectToAction("Login", "Account");
      }

    if (ModelState.IsValid)
{
      viewModel.NewsArticles = await _newsArticleService.GetNewsByDateRangeAsync(viewModel.StartDate, viewModel.EndDate);
    }

       return View(viewModel);
    }
    }
}
