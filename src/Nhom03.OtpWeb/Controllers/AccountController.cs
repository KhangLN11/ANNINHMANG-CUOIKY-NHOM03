using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Nhom03.OtpWeb.Models;
using Nhom03.OtpWeb.Services;
using QRCoder;

namespace Nhom03.OtpWeb.Controllers;

[Route("Account")]
public sealed class AccountController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly ITotpService _totpService;
    private readonly ITotpReplayGuard _replayGuard;

    public AccountController(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        ITotpService totpService,
        ITotpReplayGuard replayGuard)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _totpService = totpService;
        _replayGuard = replayGuard;
    }

    [Authorize]
    [HttpGet("SetupAuthenticator")]
    public async Task<IActionResult> SetupAuthenticator()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
            return Challenge();

        var key = await _userManager.GetAuthenticatorKeyAsync(user);
        if (string.IsNullOrWhiteSpace(key))
        {
            var result = await _userManager.ResetAuthenticatorKeyAsync(user);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Không thể tạo khóa Authenticator. Vui lòng thử lại.");
                return View(new AuthenticatorSetupViewModel());
            }
            key = await _userManager.GetAuthenticatorKeyAsync(user);
        }

        if (string.IsNullOrWhiteSpace(key))
            return Problem("Identity không trả về khóa Authenticator.");

        var name = user.Email ?? user.UserName ?? user.Id;
        var provisioningUri = _totpService.CreateProvisioningUri(name, key);
        using var qrGenerator = new QRCodeGenerator();
        using var qrData = qrGenerator.CreateQrCode(provisioningUri, QRCodeGenerator.ECCLevel.Q);
        var qrBytes = new PngByteQRCode(qrData).GetGraphic(8);

        return View(new AuthenticatorSetupViewModel
        {
            ManualEntryKey = key,
            QrCodeDataUrl = $"data:image/png;base64,{Convert.ToBase64String(qrBytes)}"
        });
    }

    [Authorize]
    [HttpPost("SetupAuthenticator")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetupAuthenticator(AuthenticatorSetupViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
            return Challenge();

        var key = await _userManager.GetAuthenticatorKeyAsync(user);
        if (string.IsNullOrWhiteSpace(key))
            return BadRequest("Không tìm thấy khóa thiết lập. Hãy tải lại trang.");

        if (!ModelState.IsValid || !_totpService.TryValidate(key, model.Code, out _))
        {
            ModelState.AddModelError(nameof(model.Code), "Mã không đúng hoặc đã hết hạn. Hãy nhập mã hiện tại trong ứng dụng Authenticator.");
            return await SetupAuthenticator();
        }

        var result = await _userManager.SetTwoFactorEnabledAsync(user, true);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return await SetupAuthenticator();
        }

        return RedirectToAction(nameof(AuthenticatorEnabled));
    }

    [Authorize]
    [HttpGet("AuthenticatorEnabled")]
    public async Task<IActionResult> AuthenticatorEnabled()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null || !await _userManager.GetTwoFactorEnabledAsync(user))
            return Forbid();
        return View();
    }

    [AllowAnonymous]
    [HttpGet("VerifyOtp")]
    public IActionResult VerifyOtp()
    {
        return PendingOtpSession.GetUserId(HttpContext.Session) is null
            ? RedirectToPage("/Account/Login", new { area = "Identity" })
            : View(new VerifyOtpViewModel());
    }

    [AllowAnonymous]
    [HttpPost("VerifyOtp")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyOtp(VerifyOtpViewModel model)
    {
        var userId = PendingOtpSession.GetUserId(HttpContext.Session);
        if (string.IsNullOrWhiteSpace(userId))
            return RedirectToPage("/Account/Login", new { area = "Identity" });

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null || !await _userManager.GetTwoFactorEnabledAsync(user))
        {
            PendingOtpSession.Consume(HttpContext.Session);
            ModelState.AddModelError(string.Empty, "Phiên xác thực không hợp lệ. Hãy đăng nhập lại.");
            return View(model);
        }

        var key = await _userManager.GetAuthenticatorKeyAsync(user);
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(key)
            || !_totpService.TryValidate(key, model.Code, out var timeStep)
            || !_replayGuard.TryConsume(user.Id, timeStep))
        {
            ModelState.AddModelError(nameof(model.Code), "Mã OTP sai, hết hạn hoặc đã được sử dụng.");
            return View(model);
        }

        // Remove the pending state before issuing the full authentication cookie.
        PendingOtpSession.Consume(HttpContext.Session);
        await _signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpGet("Profile")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Profile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
            return Challenge();

        var twoFactorEnabled = await _userManager.GetTwoFactorEnabledAsync(user);
        return View(new ProfileViewModel
        {
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            UserName = user.UserName ?? string.Empty,
            TwoFactorEnabled = twoFactorEnabled,
            EmailConfirmed = user.EmailConfirmed
        });
    }

    [HttpPost("Logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        PendingOtpSession.Consume(HttpContext.Session);
        HttpContext.Session.Clear();
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(LoggedOut));
    }

    [AllowAnonymous]
    [HttpGet("LoggedOut")]
    public IActionResult LoggedOut()
    {
        return View();
    }
}