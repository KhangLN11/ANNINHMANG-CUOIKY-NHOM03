namespace Nhom03.OtpWeb.Services;

/// <summary>Shared handoff contract for the password branch and the TOTP branch.</summary>
public static class PendingOtpSession
{
    public const string UserIdKey = "Otp.PendingUserId";
    public const string ExpiresAtKey = "Otp.PendingExpiresAt";
    public const int LifetimeMinutes = 5;

    public static void Begin(ISession session, string userId)
    {
        session.SetString(UserIdKey, userId);
        session.SetString(ExpiresAtKey, DateTimeOffset.UtcNow.AddMinutes(LifetimeMinutes).ToUnixTimeSeconds().ToString());
    }

    public static string? GetUserId(ISession session)
    {
        var userId = session.GetString(UserIdKey);
        var expiresAt = session.GetString(ExpiresAtKey);
        if (string.IsNullOrWhiteSpace(userId)
            || !long.TryParse(expiresAt, out var timestamp)
            || DateTimeOffset.UtcNow.ToUnixTimeSeconds() >= timestamp)
        {
            Consume(session);
            return null;
        }

        return userId;
    }

    public static void Consume(ISession session)
    {
        session.Remove(UserIdKey);
        session.Remove(ExpiresAtKey);
    }
}
