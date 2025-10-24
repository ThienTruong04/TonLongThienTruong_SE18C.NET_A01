using Microsoft.AspNetCore.Mvc;
using TonLongThienTruong_SE18C.NET_A01.Helpers;
using TonLongThienTruong_SE18C.NET_A01.Services;
using TonLongThienTruong_SE18C.NET_A01.ViewModels;

namespace TonLongThienTruong_SE18C.NET_A01.Controllers
{
    public class AccountController : Controller
    {
        private readonly ISystemAccountService _accountService;
    private readonly IConfiguration _configuration;

        public AccountController(ISystemAccountService accountService, IConfiguration configuration)
        {
_accountService = accountService;
      _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Login()
        {
   return View();
        }

     [HttpPost]
  [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
 if (!ModelState.IsValid)
     {
        return View(model);
            }

       // Check if admin credentials
   var adminEmail = _configuration["AdminAccount:Email"];
            var adminPassword = _configuration["AdminAccount:Password"];

       if (model.Email == adminEmail && model.Password == adminPassword)
     {
        HttpContext.Session.SetString(SessionHelper.SessionKeyUserEmail, model.Email);
      HttpContext.Session.SetString(SessionHelper.SessionKeyUserId, "0");
 HttpContext.Session.SetString(SessionHelper.SessionKeyUserName, "Administrator");
              HttpContext.Session.SetInt32(SessionHelper.SessionKeyUserRole, 0); // Admin role = 0
  
      return RedirectToAction("Index", "SystemAccounts");
            }

     // Check database credentials
        var account = await _accountService.AuthenticateAsync(model.Email, model.Password);
        
            if (account != null)
   {
    HttpContext.Session.SetString(SessionHelper.SessionKeyUserEmail, account.AccountEmail ?? "");
    HttpContext.Session.SetString(SessionHelper.SessionKeyUserId, account.AccountID.ToString());
        HttpContext.Session.SetString(SessionHelper.SessionKeyUserName, account.AccountName ?? "User");
              HttpContext.Session.SetInt32(SessionHelper.SessionKeyUserRole, account.AccountRole ?? 2);

       // Redirect based on role
       if (account.AccountRole == 1) // Staff
        {
  return RedirectToAction("Index", "NewsArticles");
          }
      else if (account.AccountRole == 2) // Lecturer
                {
return RedirectToAction("Index", "Home");
     }
            }

            ModelState.AddModelError("", "Invalid email or password");
return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
     return RedirectToAction("Login");
     }

        [HttpGet]
        public async Task<IActionResult> Profile()
     {
     var userIdString = HttpContext.Session.GetString(SessionHelper.SessionKeyUserId);
  if (string.IsNullOrEmpty(userIdString) || userIdString == "0")
  {
            return RedirectToAction("Login");
            }

            var userId = short.Parse(userIdString);
          var account = await _accountService.GetAccountByIdAsync(userId);
            
if (account == null)
         {
        return NotFound();
          }

        return View(account);
        }

  [HttpPost]
        [ValidateAntiForgeryToken]
   public async Task<IActionResult> Profile(Models.SystemAccount model)
        {
         if (!ModelState.IsValid)
    {
    return View(model);
          }

        try
            {
         await _accountService.UpdateAccountAsync(model);
       TempData["SuccessMessage"] = "Profile updated successfully";
     return RedirectToAction("Profile");
          }
            catch (Exception ex)
            {
     ModelState.AddModelError("", $"Error updating profile: {ex.Message}");
       return View(model);
          }
        }
    }
}
