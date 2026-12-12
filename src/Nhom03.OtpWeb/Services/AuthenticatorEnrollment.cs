using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Nhom03.OtpWeb.Controllers;

namespace Nhom03.OtpWeb.Services;

// Supply a request-only identity for Gia's [Authorize] setup actions.
// The normal application cookie remains absent until the controller accepts the code.
public sealed class AuthenticatorEnrollment(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, UserManager<IdentityUser> users)
    {
        var action = context.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>();
        if (action?.ControllerTypeInfo.AsType() != typeof(AccountController)
            || action.ActionName != nameof(AccountController.SetupAuthenticator)
            || context.User.Identity?.IsAuthenticated == true)
        {
            await next(context);
            return;
        }

        var id = PendingOtpSession.GetUserId(context.Session);
        var user = id == null ? null : await users.FindByIdAsync(id);
        if (user == null || user.TwoFactorEnabled || await users.IsLockedOutAsync(user))
        {
            await context.ChallengeAsync();
            return;
        }

        var original = context.User;
        context.User = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, user.Id)], nameof(AuthenticatorEnrollment)));
        try
        {
            await next(context);
        }
        finally
        {
            context.User = original;
        }
    }
}

public sealed class CompleteEnrollment(SignInManager<IdentityUser> signIn, ITotpReplayGuard replay)
    : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        var http = context.HttpContext;
        if (http.User.Identity?.AuthenticationType == nameof(AuthenticatorEnrollment)
            && context.Result is RedirectToActionResult { ActionName: nameof(AccountController.AuthenticatorEnabled) })
        {
            var user = await signIn.UserManager.GetUserAsync(http.User);
            var id = PendingOtpSession.GetUserId(http.Session);
            PendingOtpSession.Consume(http.Session);
            if (user == null || !user.TwoFactorEnabled || user.Id != id
                || !replay.TryConsume(user.Id, DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30))
                context.Result = new ChallengeResult();
            else
                await signIn.SignInAsync(user, isPersistent: false);
        }
        await next();
    }
}
