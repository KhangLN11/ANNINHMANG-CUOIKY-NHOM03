using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Nhom03.OtpWeb.Services;

namespace Nhom03.OtpWeb.Areas.Identity.Pages.Account;

[AllowAnonymous]
[AccountStorageExceptionFilter]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class LoginModel(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) : PageModel
{
    [BindProperty, Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = "";

    [BindProperty, Required, DataType(DataType.Password), Display(Name = "Mật khẩu")]
    [StringLength(128)]
    public string Password { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        if (User.Identity?.IsAuthenticated == true)
            return LocalRedirect("~/");

        PendingOtpSession.Consume(HttpContext.Session);
        if (!ModelState.IsValid)
            return Page();

        var user = await users.FindByNameAsync(Email.Trim());
        if (user != null && (await signIn.CheckPasswordSignInAsync(user, Password, lockoutOnFailure: true)).Succeeded)
        {
            var action = user.TwoFactorEnabled ? "VerifyOtp" : "SetupAuthenticator";
            PendingOtpSession.Begin(HttpContext.Session, user.Id);
            return RedirectToAction(action, "Account", new { area = "" });
        }

        ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng, hoặc tài khoản bị khóa.");
        return Page();
    }
}
