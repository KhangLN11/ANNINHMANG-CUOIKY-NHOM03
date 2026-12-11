using System.Security.Cryptography;
using System.Text;

namespace Nhom03.OtpWeb.Services;

public sealed class TotpService : ITotpService
{
    private const int Digits = 6;
    private const int PeriodSeconds = 30;

    public string CreateProvisioningUri(string accountName, string secret)
    {
        var label = Uri.EscapeDataString($"3egis:{accountName}");
        return $"otpauth://totp/{label}?secret={Uri.EscapeDataString(secret)}&issuer=3egis&algorithm=SHA1&digits={Digits}&period={PeriodSeconds}";
    }

    public bool TryValidate(string secret, string code, out long timeStep)
    {
        timeStep = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / PeriodSeconds;
        if (code.Length != Digits || code.Any(c => c is < '0' or > '9'))
            return false;

        byte[] key;
        try
        {
            key = DecodeBase32(secret);
        }
        catch (FormatException)
        {
            return false;
        }

        var counter = BitConverter.GetBytes(System.Net.IPAddress.HostToNetworkOrder(timeStep));
        var hash = HMACSHA1.HashData(key, counter);
        var offset = hash[^1] & 0x0f;
        var binary = ((hash[offset] & 0x7f) << 24)
            | ((hash[offset + 1] & 0xff) << 16)
            | ((hash[offset + 2] & 0xff) << 8)
            | (hash[offset + 3] & 0xff);
        var expected = (binary % 1_000_000).ToString($"D{Digits}");
        return CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(expected), Encoding.ASCII.GetBytes(code));
    }

    private static byte[] DecodeBase32(string value)
    {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        var output = new List<byte>();
        var buffer = 0;
        var bits = 0;
        foreach (var raw in value.TrimEnd('=').ToUpperInvariant())
        {
            var digit = alphabet.IndexOf(raw);
            if (digit < 0)
                throw new FormatException("Invalid Base32 secret.");
            buffer = (buffer << 5) | digit;
            bits += 5;
            if (bits >= 8)
            {
                output.Add((byte)(buffer >> (bits - 8)));
                bits -= 8;
            }
        }

        if (output.Count == 0)
            throw new FormatException("Empty Base32 secret.");
        return output.ToArray();
    }
}
