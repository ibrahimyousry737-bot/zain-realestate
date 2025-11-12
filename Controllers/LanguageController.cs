using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Localization;

namespace Zain_Elhilaly.Controllers
{
    public class LanguageController : Controller
    {
        [HttpPost]
        [IgnoreAntiforgeryToken] // Allow language switching without antiforgery token for simplicity
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            // Validate culture
            if (culture != "en" && culture != "ar")
            {
                culture = "en";
            }

            // Set cookie
            Response.Cookies.Append("Culture", culture, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                HttpOnly = false, // Allow JavaScript access if needed
                Secure = false, // Set to true in production with HTTPS
                SameSite = SameSiteMode.Lax
            });
            
            // Also set the culture cookie for RequestLocalization
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new Microsoft.AspNetCore.Localization.RequestCulture(culture)),
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    HttpOnly = false,
                    Secure = false,
                    SameSite = SameSiteMode.Lax
                });

            // Redirect back to the return URL or home
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }
    }
}

