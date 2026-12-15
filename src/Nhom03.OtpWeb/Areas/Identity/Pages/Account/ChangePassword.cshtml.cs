using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Nhom03.OtpWeb.Areas.Identity.Pages.Account;

[Authorize]
[AccountStorageExceptionFilter]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ChangePasswordModel(
    UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) : PageModel
{
    [BindProperty, Required(ErrorMessage = "Hãy nhập mật khẩu hiện tại.")]
    public string CurrentPassword { get; set; } = "";

    [BindProperty, Required(ErrorMessage = "Hãy nhập mật khẩu mới.")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "Mật khẩu mới phải có từ 8 đến 128 ký tự.")]
    public string NewPassword { get; set; } = "";

    [BindProperty, Required(ErrorMessage = "Hãy xác nhận mật khẩu mới.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Mật khẩu xác nhận không khớp.")]
    public string ConfirmPassword { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        if (CurrentPassword == NewPassword)
        {
            ModelState.AddModelError(nameof(NewPassword), "Hãy chọn mật khẩu khác mật khẩu hiện tại.");
            return Page();
        }

        var user = await users.GetUserAsync(User);
        if (user is null)
            return Challenge();

        var result = await users.ChangePasswordAsync(user, CurrentPassword, NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                var message = error.Code switch
                {
                    "PasswordMismatch" => "Mật khẩu hiện tại không đúng.",
                    "PasswordRequiresDigit" => "Hãy thêm chữ số.",
                    "PasswordRequiresUpper" => "Hãy thêm chữ hoa.",
                    "PasswordRequiresLower" => "Hãy thêm chữ thường.",
                    "PasswordRequiresNonAlphanumeric" => "Hãy thêm ký tự đặc biệt.",
                    _ => "Không thể đổi mật khẩu. Vui lòng thử lại."
                };
                ModelState.AddModelError(string.Empty, message);
            }
            return Page();
        }

        await signIn.RefreshSignInAsync(user);
        TempData["PasswordChanged"] = true;
        return RedirectToAction("Profile", "Home", new { area = "" });
    }
}
