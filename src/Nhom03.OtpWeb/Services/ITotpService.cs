namespace Nhom03.OtpWeb.Services;

public interface ITotpService
{
    string CreateProvisioningUri(string accountName, string secret);
    bool TryValidate(string secret, string code, out long timeStep);
}

public interface ITotpReplayGuard
{
    bool TryConsume(string userId, long timeStep);
}
