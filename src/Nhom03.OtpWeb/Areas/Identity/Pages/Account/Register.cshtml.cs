using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Nhom03.OtpWeb.Areas.Identity.Pages.Account;

[AllowAnonymous]
[AccountStorageExceptionFilter]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class RegisterModel(UserManager<IdentityUser> users) : PageModel
{
    [BindProperty, Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = "";

    [BindProperty, Required, DataType(DataType.Password), Display(Name = "Mật khẩu")]
    [StringLength(128, MinimumLength = 8)]
    public string Password { get; set; } = "";

    [BindProperty, Required, DataType(DataType.Password), Display(Name = "Nhập lại mật khẩu")]
    [Compare(nameof(Password), ErrorMessage = "Mật khẩu xác nhận không khớp.")]
    public string ConfirmPassword { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        if (User.Identity?.IsAuthenticated == true)
            return LocalRedirect("~/");

        if (!ModelState.IsValid)
            return Page();

        var email = Email.Trim();
        try
        {
            var result = await users.CreateAsync(new IdentityUser { UserName = email, Email = email }, Password);
            if (result.Succeeded)
                return RedirectToPage("./Login");

            foreach (var error in result.Errors)
            {
                if (error.Code is "DuplicateUserName" or "DuplicateEmail")
                    return DuplicateEmail();

                ModelState.AddModelError(string.Empty, error.Description);
            }
            return Page();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            // Two requests may pass validation before the unique username index is checked.
            return DuplicateEmail();
        }
    }

    private PageResult DuplicateEmail()
    {
        ModelState.AddModelError(nameof(Email), "Email đã được sử dụng.");
        return Page();
    }
}
