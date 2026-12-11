using System.Collections.Concurrent;

namespace Nhom03.OtpWeb.Services;

/// <summary>Single-process replay protection. Replace with a persistent store before multi-instance deployment.</summary>
public sealed class InMemoryTotpReplayGuard : ITotpReplayGuard
{
    private readonly ConcurrentDictionary<string, long> _lastUsedStep = new(StringComparer.Ordinal);

    public bool TryConsume(string userId, long timeStep)
    {
        while (true)
        {
            if (!_lastUsedStep.TryGetValue(userId, out var previous))
                return _lastUsedStep.TryAdd(userId, timeStep);
            if (timeStep <= previous)
                return false;
            if (_lastUsedStep.TryUpdate(userId, timeStep, previous))
                return true;
        }
    }
}
