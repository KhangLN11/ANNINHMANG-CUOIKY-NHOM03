using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Nhom03.OtpWeb.Areas.Identity.Pages.Account;

// Keep form values and database details out of development error pages too.
public sealed class AccountStorageExceptionFilter : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        if (context.Exception is not (SqliteException or DbUpdateException))
            return;

        context.HttpContext.RequestServices.GetRequiredService<ILogger<AccountStorageExceptionFilter>>()
            .LogError("Account storage failure: {ErrorType}", context.Exception.GetType().Name);
        context.Result = new ContentResult
        {
            StatusCode = StatusCodes.Status503ServiceUnavailable,
            Content = "Tạm thời không thể xử lý tài khoản. Vui lòng thử lại sau."
        };
        context.ExceptionHandled = true;
    }
}
