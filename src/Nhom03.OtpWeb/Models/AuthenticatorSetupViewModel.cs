using System.ComponentModel.DataAnnotations;

namespace Nhom03.OtpWeb.Models;

public sealed class AuthenticatorSetupViewModel
{
    [Required]
    [RegularExpression("^[0-9]{6}$", ErrorMessage = "Mã xác thực phải gồm đúng 6 chữ số.")]
    [Display(Name = "Mã xác thực")]
    public string Code { get; set; } = string.Empty;

    public string ManualEntryKey { get; set; } = string.Empty;
    public string QrCodeDataUrl { get; set; } = string.Empty;
}

public sealed class VerifyOtpViewModel
{
    [Required]
    [RegularExpression("^[0-9]{6}$", ErrorMessage = "Mã xác thực phải gồm đúng 6 chữ số.")]
    [Display(Name = "Mã xác thực")]
    public string Code { get; set; } = string.Empty;
}

public sealed class ProfileViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public bool TwoFactorEnabled { get; set; }
    public bool EmailConfirmed { get; set; }
}